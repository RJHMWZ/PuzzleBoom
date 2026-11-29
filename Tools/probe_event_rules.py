"""Native board event fixtures independent of the dealer and rendering."""
import json
import struct
from extract_reference_rules import NativeImage, ROOT


def probe(event, seed, pattern):
    n=NativeImage(ROOT/'LocalReference/APK/lib/x86_64/libbluzzle.so')
    g,_=n.classic_game(8,10)
    before=[]
    for y in range(10):
        for x in range(8):
            if (x*17+y*11+seed)%13<pattern:
                value=1+(x+y)%5
                n.uc.mem_write(g+y*10+x,bytes([value]))
                n.uc.mem_write(g+120+(y*10+x)*2,struct.pack('<H',1+x+y*8))
                before.append({'x':x,'y':y,'value':value})
    n.uc.mem_write(g+552,struct.pack('<Q',seed))
    result=n.alloc(320)
    if event=='stones':
        n.call('_ZN7bluzzle11BluzzleGame10DropStonesEiPNS_10MoveResultE',g,3,result)
    elif event=='rise':
        n.call('_ZN7bluzzle11BluzzleGame4RiseERNS_10MoveResultE',g,result)
    else:
        n.call('_ZN7bluzzle11BluzzleGame11SpawnGoldenEPNS_10MoveResultE',g,result)
    after=[{'x':x,'y':y,'value':n.read(g+y*10+x,1)[0]} for y in range(10) for x in range(8) if n.read(g+y*10+x,1)!=b'\0']
    gold=list(n.unpack('<ii',g+576)) if n.read(g+584,1)==b'\x01' else []
    return {'event':event,'seed':str(seed),'width':8,'height':10,'before':before,'after':after,'gold':gold,'state':str(n.unpack('<Q',g+552)[0])}


if __name__=='__main__':
    cases=[probe(event,seed,pattern) for event in ('stones','rise','gold') for seed,pattern in ((12345,0),(54321,4),(987654321,11))]
    (ROOT/'Documentation/Reference/event-fixtures.json').write_text(json.dumps({'cases':cases},indent=2),encoding='utf-8')
    print('Wrote',len(cases),'native event fixtures')
