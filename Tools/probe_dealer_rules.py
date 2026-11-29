"""Reproducible native dealer fixtures, including the SplitMix64 continuation state."""
import json
import struct
from extract_reference_rules import NativeImage, ROOT


def probe(seed, stage, pattern, revive=False):
    n = NativeImage(ROOT/'LocalReference/APK/lib/x86_64/libbluzzle.so')
    g, hook = n.classic_game()
    n.uc.hook_del(hook)
    width,height = ((6,8) if stage==1 else (8,10) if stage<5 else (10,12))
    cells = [(x,y) for y in range(height) for x in range(width)
             if pattern and ((x*17+y*11+seed)%13 < pattern)]
    n.uc.mem_write(g+552,struct.pack('<Qiii',seed,width,height,stage-1))
    for x,y in cells:
        n.uc.mem_write(g+y*10+x,b'\x01')
    if revive:
        n.uc.mem_write(g+400,struct.pack('<i',1))
        n.call('_ZN7bluzzle11BluzzleGame6ReviveEv',g)
    else:
        n.call('_ZN7bluzzle11BluzzleGame10RefillTrayEv',g)
    tray = [n.unpack('<iB',g+364+i*12) for i in range(3)]
    return {'seed':str(seed),'stage':stage,'width':width,'height':height,'revive':revive,
            'cells':[x+y*10 for x,y in cells],
            'pieces':[v[0] for v in tray],'colors':[v[1]-1 for v in tray],
            'state':str(n.unpack('<Q',g+552)[0])}


if __name__=='__main__':
    cases=[]
    for stage in (1,2,3,4,5,7):
        for seed,pattern in ((12345,0),(987654321,5),(112233,10)):
            case=probe(seed,stage,pattern);cases.append(case)
            print(stage,seed,case['pieces'],case['colors'],flush=True)
    for seed,pattern in ((12345,0),(987654321,5),(112233,10)):
        cases.append(probe(seed,3,pattern,revive=True))
    (ROOT/'Documentation/Reference/dealer-fixtures.json').write_text(json.dumps({'cases':cases},indent=2),encoding='utf-8')
