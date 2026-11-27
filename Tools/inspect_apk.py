"""Reproducible, read-only APK inspection. No native code translation.

Run: python Tools/inspect_apk.py --android-player "path/to/Editor/Data/PlaybackEngines/AndroidPlayer"
Original binary extraction stays outside Unity's Assets folder.
"""
import argparse
import csv
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
import zipfile

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'Documentation/Reference'
CACHE = ROOT / 'LocalReference/APK'


def write(path, text):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding='utf-8')


def uleb(data, offset):
    value = shift = 0
    while True:
        b = data[offset]
        offset += 1
        value |= (b & 127) << shift
        if not b & 128:
            return value, offset
        shift += 7


def dex_report(data):
    count, table = struct.unpack_from('<II', data, 56)
    strings = []
    for i in range(count):
        offset = struct.unpack_from('<I', data, table + i * 4)[0]
        _, offset = uleb(data, offset)
        strings.append(data[offset:data.index(0, offset)].decode('utf-8', 'replace'))
    type_count, type_off = struct.unpack_from('<II', data, 64)
    types = [strings[struct.unpack_from('<I', data, type_off+i*4)[0]] for i in range(type_count)]
    class_count, class_off = struct.unpack_from('<II', data, 96)
    classes = []
    for i in range(class_count):
        entry = struct.unpack_from('<8I', data, class_off + i*32)
        name = types[entry[0]]
        if 'bluzzle' in name.lower() or 'wlw' in name.lower():
            classes.append({'name': name, 'access_flags': hex(entry[1]), 'class_data_offset': entry[6]})
    return {'magic': repr(data[:8]), 'string_count': count, 'type_count': type_count,
            'class_count': class_count, 'game_classes': classes,
            'game_strings': [s for s in strings if re.search('bluzzle|shmoffee|aboelbisher|native|wlw', s, re.I)]}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--android-player', type=Path, required=True)
    args = parser.parse_args()
    apk = ROOT / 'Assets/Reference/ShmoffeeStudios_Bluzzle.apk'
    OUT.mkdir(parents=True, exist_ok=True)
    rows = []
    with zipfile.ZipFile(apk) as z:
        bad = z.testzip()
        if bad:
            raise ValueError('ZIP integrity failure: ' + bad)
        for info in z.infolist():
            if info.is_dir():
                continue
            data = z.read(info.filename)
            rows.append({'path': info.filename, 'bytes': len(data), 'compressed_bytes': info.compress_size,
                         'sha256': hashlib.sha256(data).hexdigest()})
            target = (CACHE / info.filename).resolve()
            if not target.is_relative_to(CACHE.resolve()):
                raise ValueError('Unsafe archive path')
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(data)
            if info.filename.startswith('assets/shaders/'):
                write(OUT / 'Shaders' / Path(info.filename).name,
                      data.decode('utf-8-sig').replace('\r\r\n', '\n').replace('\r\n', '\n'))
            # Import only resources whose bundled license explicitly covers reuse.
            dest = None
            if info.filename.startswith('assets/fonts/'):
                dest = ROOT / 'Assets/Art/Fonts' / Path(info.filename).name
            if info.filename.startswith('assets/music/'):
                dest = ROOT / 'Assets/Audio/Music' / Path(info.filename).name
            if info.filename.startswith('assets/sounds/'):
                dest = ROOT / 'Assets/Audio/SFX' / Path(info.filename).name
            if dest:
                dest.parent.mkdir(parents=True, exist_ok=True)
                dest.write_bytes(data)
        write(OUT / 'dex-summary.json', json.dumps(dex_report(z.read('classes.dex')), indent=2, ensure_ascii=False))
    with (OUT / 'apk-inventory.csv').open('w', newline='', encoding='utf-8') as f:
        writer = csv.DictWriter(f, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)
    aapt = args.android_player / 'SDK/build-tools/34.0.0/aapt.exe'
    for name, command in [('manifest-tree.txt', ['dump', 'xmltree', str(apk), 'AndroidManifest.xml']),
                          ('package-badging.txt', ['dump', 'badging', str(apk)])]:
        result = subprocess.run([str(aapt), *command], capture_output=True, check=True)
        write(OUT / name, result.stdout.decode('utf-8', 'replace'))
    bin_dir = args.android_player / 'NDK/toolchains/llvm/prebuilt/windows-x86_64/bin'
    for arch in ['arm64-v8a', 'x86_64']:
        lib = CACHE / 'lib' / arch / 'libbluzzle.so'
        result = subprocess.run([str(bin_dir / 'llvm-readelf.exe'), '-h', '-d', '--dyn-syms', str(lib)],
                                capture_output=True, check=True)
        write(OUT / (arch + '-elf.txt'), result.stdout.decode('utf-8', 'replace'))
        result = subprocess.run([str(bin_dir / 'llvm-strings.exe'), '-n', '5', str(lib)], capture_output=True, check=True)
        strings = result.stdout.decode('utf-8', 'replace').splitlines()
        pattern = r'bluzzle|MakeBlock|Classic|Adventure|Zen|combo|score|rotate|gold|theme|tray|level|clear|pause|settings|shader|music|sounds|game.over|drag|tutorial|endless|timed'
        write(OUT / (arch + '-strings-filtered.txt'), '\n'.join(s for s in strings if re.search(pattern, s, re.I)))
    import soundfile as sf
    audio = []
    for folder in ['Music', 'SFX']:
        for file in sorted((ROOT / 'Assets/Audio' / folder).glob('*.ogg')):
            info = sf.info(file)
            audio.append({'path': file.relative_to(ROOT).as_posix(), 'seconds': round(info.duration, 4),
                          'sample_rate': info.samplerate, 'channels': info.channels, 'encoding': info.subtype})
    write(OUT / 'audio-inventory.json', json.dumps(audio, indent=2))
    write(OUT / 'apk-fingerprint.json', json.dumps({'path': apk.relative_to(ROOT).as_posix(),
          'sha256': hashlib.sha256(apk.read_bytes()).hexdigest(), 'entries': len(rows), 'zip_integrity': 'passed'}, indent=2))
    print(f'Inspected {len(rows)} files; {len(audio)} original audio files imported losslessly. Reports: {OUT}')


if __name__ == '__main__':
    main()
