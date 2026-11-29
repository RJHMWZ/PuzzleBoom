"""Inspect the supplied APK's pure game functions offline; never load its Android app.

Dependencies: pyelftools, unicorn. Native binaries remain in ignored LocalReference.
The emulation implements only memory allocation/libc, and rejects unknown imports.
"""
import argparse
import hashlib
import json
from pathlib import Path
import struct
import zipfile

from elftools.elf.elffile import ELFFile
from unicorn import Uc, UC_ARCH_X86, UC_MODE_64, UC_HOOK_CODE
from unicorn.x86_const import *

ROOT = Path(__file__).resolve().parents[1]


class NativeImage:
    def __init__(self, path):
        self.stream = open(path, 'rb')
        self.elf = ELFFile(self.stream)
        self.uc = Uc(UC_ARCH_X86, UC_MODE_64)
        self.uc.mem_map(0, 0x500000)
        for segment in self.elf.iter_segments():
            if segment['p_type'] == 'PT_LOAD':
                self.uc.mem_write(segment['p_vaddr'], segment.data())
        self.uc.mem_map(0x10000000, 0x8000000)
        self.uc.mem_map(0x20000000, 0x800000)
        self.uc.mem_map(0x30000000, 0x1000)
        self.uc.mem_map(0x40000000, 0x100000)
        self.uc.mem_map(0x50000000, 0x1000)
        self.uc.reg_write(UC_X86_REG_FS_BASE, 0x50000000)
        self.heap = 0x10000000
        self.imports = {}
        symbols = self.elf.get_section_by_name('.dynsym')
        self.symbols = {s.name: s['st_value'] for s in symbols.iter_symbols() if s['st_value']}
        for section in self.elf.iter_sections():
            if section['sh_type'] != 'SHT_RELA':
                continue
            for relocation in section.iter_relocations():
                kind = relocation['r_info_type']
                if kind == 8:
                    value = relocation['r_addend']
                elif kind in (1, 6, 7):
                    sym = symbols.get_symbol(relocation['r_info_sym'])
                    value = sym['st_value']
                    if not value:
                        value = 0x40000000 + relocation['r_info_sym'] * 16
                        self.imports[value] = sym.name
                        self.uc.mem_write(value, b'\xc3')
                    value += relocation['r_addend']
                else:
                    continue
                self.uc.mem_write(relocation['r_offset'], struct.pack('<Q', value & ((1 << 64) - 1)))
        self.uc.hook_add(UC_HOOK_CODE, self._import, begin=0x40000000, end=0x400fffff)

    def alloc(self, size):
        result = self.heap
        self.heap += (max(16, size) + 15) & ~15
        if self.heap >= 0x18000000:
            raise RuntimeError('Native allocation budget exceeded')
        return result

    def read(self, address, size):
        return bytes(self.uc.mem_read(address, size))

    def unpack(self, fmt, address):
        return struct.unpack(fmt, self.read(address, struct.calcsize(fmt)))

    def _import(self, uc, address, size, _):
        name = self.imports.get(address, '')
        a, b, c = [uc.reg_read(r) for r in (UC_X86_REG_RDI, UC_X86_REG_RSI, UC_X86_REG_RDX)]
        result = 0
        if name in ('_Znwm', '_Znam', 'malloc'):
            result = self.alloc(a)
        elif name == 'calloc':
            result = self.alloc(a * b)
        elif name in ('free', '_ZdlPv', '_ZdlPvm', '_ZdaPv', '_ZdaPvm', '__cxa_atexit', 'pthread_mutex_lock', 'pthread_mutex_unlock'):
            pass
        elif name in ('memcpy', 'memmove', '__memcpy_chk', '__memmove_chk'):
            uc.mem_write(a, self.read(b, c)); result = a
        elif name in ('memset', '__memset_chk'):
            uc.mem_write(a, bytes([b & 255]) * c); result = a
        elif name == 'memcmp':
            x, y = self.read(a, c), self.read(b, c)
            result = (x > y) - (x < y)
        elif name == 'strlen':
            while self.read(a + result, 1) != b'\0':
                result += 1
        elif name == '__cxa_guard_acquire':
            result = int(self.read(a, 1) == b'\0')
        elif name == '__cxa_guard_release':
            uc.mem_write(a, b'\1')
        elif name == 'syscall' and a in (186, 202):
            result = 1 if a == 186 else 0  # single emulated thread: gettid/futex
        elif name == 'wmemchr':
            for i in range(c):
                if self.unpack('<I', a + i * 4)[0] == b:
                    result = a + i * 4; break
        else:
            raise RuntimeError('Unsupported native import: ' + name)
        uc.reg_write(UC_X86_REG_RAX, result & ((1 << 64) - 1))

    def call(self, symbol, *args):
        entry = self.symbols[symbol] if isinstance(symbol, str) else symbol
        stack = 0x207ffff8
        self.uc.mem_write(stack, struct.pack('<Q', 0x30000000))
        self.uc.reg_write(UC_X86_REG_RSP, stack)
        for reg, arg in zip((UC_X86_REG_RDI, UC_X86_REG_RSI, UC_X86_REG_RDX, UC_X86_REG_RCX, UC_X86_REG_R8, UC_X86_REG_R9), args):
            self.uc.reg_write(reg, arg)
        self.uc.emu_start(entry, 0x30000000, timeout=50000000, count=500000000)
        if self.uc.reg_read(UC_X86_REG_RIP) != 0x30000000:
            raise RuntimeError('Native execution budget exceeded at ' + hex(self.uc.reg_read(UC_X86_REG_RIP)))
        return self.uc.reg_read(UC_X86_REG_RAX)

    def vector(self, address, stride):
        start, end = self.unpack('<QQ', address)
        if end < start or (end-start) % stride or end-start > 1000000:
            raise ValueError('Invalid vector')
        return range(start, end, stride)

    def skip(self, symbol):
        """Exclude unrelated work (e.g. the dealer) from a focused rules probe."""
        def leave(uc, address, size, _):
            stack = uc.reg_read(UC_X86_REG_RSP)
            target = self.unpack('<Q', stack)[0]
            uc.reg_write(UC_X86_REG_RSP, stack+8)
            uc.reg_write(UC_X86_REG_RIP, target)
        at = self.symbols[symbol]
        return self.uc.hook_add(UC_HOOK_CODE, leave, begin=at, end=at)

    def classic_game(self, width=6, height=8, rush=False):
        app = self.alloc(16384)
        self.uc.reg_write(UC_X86_REG_RDI, app)
        self.uc.reg_write(UC_X86_REG_RSP, 0x207ffff8)
        # Stop before any application services are constructed: only read initialized GameRules.
        self.uc.emu_start(0x150f40, 0x1512d6)
        rules = self.alloc(128)
        self.uc.mem_write(rules, self.read(app+160, 128))
        self.call('_ZN7bluzzle13DefaultStagesEv', rules+64)
        if rush:
            self.call('_ZN7bluzzle9RushRulesEv', rules)
        game = self.alloc(1024)
        hook = self.skip('_ZN7bluzzle11BluzzleGame10RefillTrayEv')
        self.call('_ZN7bluzzle11BluzzleGameC1EmRKNS_9GameRulesE', game, 12345, rules)
        self.uc.mem_write(game+560, struct.pack('<ii',width,height))
        return game, hook


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--apk', type=Path, required=True)
    parser.add_argument('--fixtures', action='store_true', help='Regenerate native Puzzle and Flip level fixtures')
    args = parser.parse_args()
    out = ROOT / 'LocalReference/APK/lib/x86_64/libbluzzle.so'
    out.parent.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(args.apk) as archive:
        out.write_bytes(archive.read('lib/x86_64/libbluzzle.so'))
    native = NativeImage(out)
    if hashlib.sha256(args.apk.read_bytes()).hexdigest() != '0017a959afeded4742542dd94082f8a9ac9135b04e6a900b7dd8d12c63db4919':
        raise ValueError('This extractor requires the fingerprinted reference APK; re-analyze addresses for other versions')
    stages = [list(native.unpack('<8i', 0xed57c + i*32)) for i in range(6)]
    shapes = []
    for i in range(13):
        address, length, a, b = native.unpack('<QQii', 0x3f5a40 + i*24)
        shapes.append({'rows': native.read(address, length).decode(), 'metadata': [a, b]})
    all_shapes = native.call('_ZN7bluzzle9AllShapesEv')
    variants = []
    for item in native.vector(all_shapes, 40):
        variants.append({'cells': [list(native.unpack('<ii', cell)) for cell in native.vector(item, 8)],
                         'metadata': list(native.unpack('<4i', item+24))})
    report = {'apk_sha256': hashlib.sha256(args.apk.read_bytes()).hexdigest(),
              'source': 'lib/x86_64/libbluzzle.so', 'stages_raw': stages, 'shapes': shapes, 'variants': variants}
    warm = native.alloc(512)
    native.call('_ZN7bluzzle13BluzzlePuzzle9ForNumberEi', warm, 1)
    roots = [native.unpack('<i', item)[0] for item in native.vector(0x409470, 4)]
    report['puzzle_roots'] = roots
    lines = ['// Generated by Tools/extract_reference_rules.py from the fingerprinted reference APK.',
             'using System.Collections.Generic;', 'namespace Bluzzle.Game', '{', '    public static class ReferenceShapes', '    {',
             '        public static readonly int[] PuzzleRoots={' + ','.join(map(str, roots)) + '};',
             '        public static readonly int[] Next={' + ','.join(str(v['metadata'][3]) for v in variants) + '};',
             '        private static readonly Cell[][] cells={']
    for variant in variants:
        lines.append('            new[]{' + ','.join('new Cell(%d,%d)' % tuple(c) for c in variant['cells']) + '},')
    lines.extend(['        };', '        public static Piece Create(int index,int color)=>new Piece(cells[index],color);',
                  '        public static int[] Orientations(int index)', '        {',
                  '            var result=new List<int>();int next=index;do{result.Add(next);next=Next[next];}while(next!=index);return result.ToArray();',
                  '        }', '    }', '}'])
    (ROOT / 'Assets/Scripts/Pieces/ReferenceShapes.cs').write_text('\n'.join(lines)+'\n', encoding='utf-8')
    target = ROOT / 'Documentation/Reference/native-rules.json'
    target.write_text(json.dumps(report, indent=2), encoding='utf-8')
    if args.fixtures:
        levels=list(range(1,21))+[25,50,100]
        puzzles=[];flips=[]
        for level in levels:
            puzzle=native.alloc(512);native.call('_ZN7bluzzle13BluzzlePuzzle9ForNumberEi',puzzle,level)
            pieces=[native.unpack('<i',item)[0] for item in native.vector(puzzle+64,4)]
            # The app's initial tray rotation uses puzzle.seed ^ 31249, independent of generation.
            state=native.unpack('<Q',puzzle+96)[0]^31249
            for slot,root in enumerate(pieces):
                orientations=[root];next_id=variants[root]['metadata'][3]
                while next_id!=root:
                    orientations.append(next_id);next_id=variants[next_id]['metadata'][3]
                state=(state+0x9e3779b97f4a7c15)&0xffffffffffffffff
                value=state
                value=((value^(value>>30))*0xbf58476d1ce4e5b9)&0xffffffffffffffff
                value=((value^(value>>27))*0x94d049bb133111eb)&0xffffffffffffffff
                value^=value>>31
                pieces[slot]=orientations[((value>>32)*len(orientations))>>32]
            puzzles.append({'level':level,'target':[i for i,v in enumerate(native.read(puzzle,64)) if v], 'pieces':pieces})
            flip=native.alloc(512);native.call('_ZN7bluzzle11BluzzleFlip9ForNumberEi',flip,level)
            flips.append({'level':level,'size':native.unpack('<i',flip+4)[0],
                          'lit':[i for i,v in enumerate(native.read(flip+32,64)) if v],
                          'par':native.unpack('<i',flip+96)[0],
                          'pieces':[native.unpack('<i',item)[0] for item in native.vector(flip+8,4)]})
            print('Native level fixture',level,flush=True)
        (target.parent/'puzzle-fixtures.json').write_text(json.dumps({'levels':puzzles},indent=2),encoding='utf-8')
        (target.parent/'flip-fixtures.json').write_text(json.dumps({'levels':flips},indent=2),encoding='utf-8')
    print(json.dumps({'stages': stages, 'shapes': shapes, 'variant_count': len(variants)}, indent=2))


if __name__ == '__main__':
    main()
