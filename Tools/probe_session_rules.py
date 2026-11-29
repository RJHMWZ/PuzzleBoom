"""Replay a deterministic legal Classic run directly in the APK's native game model."""
import json
from extract_reference_rules import NativeImage, ROOT


def generate(seed=12345,limit=120):
    n=NativeImage(ROOT/'LocalReference/APK/lib/x86_64/libbluzzle.so')
    g,hook=n.classic_game();n.uc.hook_del(hook)
    n.uc.mem_write(g+552,seed.to_bytes(8,'little'))
    n.call('_ZN7bluzzle11BluzzleGame10RefillTrayEv',g)
    shapes=n.call('_ZN7bluzzle9AllShapesEv')
    cells=[[n.unpack('<ii',c) for c in n.vector(p,8)] for p in n.vector(shapes,40)]

    def snapshot():
        width,height=n.unpack('<ii',g+560)
        tray=[n.unpack('<iBBBBi',g+364+i*12) for i in range(3)]
        return {'width':width,'height':height,'score':n.unpack('<i',g+404)[0],
                'stage':n.unpack('<i',g+568)[0]+1,'rotations':n.unpack('<i',g+416)[0],
                'combo':n.unpack('<i',g+408)[0],'grace':n.unpack('<i',g+412)[0],
                'rise':n.unpack('<i',g+572)[0],'goldCountdown':n.unpack('<i',g+592)[0],
                'gold':list(n.unpack('<ii',g+576)) if n.read(g+584,1)==b'\x01' else [],
                'state':str(n.unpack('<Q',g+552)[0]),
                'board':''.join(str(n.read(g+y*10+x,1)[0]) for y in range(height) for x in range(width)),
                'pieces':[v[0] if v[5] else -1 for v in tray],'colors':[v[1]-1 for v in tray]}

    initial=snapshot();moves=[]
    for turn in range(limit):
        state=snapshot();w,h=state['width'],state['height'];occupied={i for i,v in enumerate(state['board']) if v!='0'}
        choices=[]
        for slot,variant in enumerate(state['pieces']):
            if variant<0:continue
            shape=cells[variant];sw=1+max(x for x,y in shape);sh=1+max(y for x,y in shape)
            for y in range(h-sh+1):
                for x in range(w-sw+1):
                    placed={(y+dy)*w+x+dx for dx,dy in shape}
                    if occupied&placed:continue
                    union=occupied|placed
                    lines=sum(all(yy*w+xx in union for xx in range(w)) for yy in range(h))+sum(all(yy*w+xx in union for yy in range(h)) for xx in range(w))
                    # Prefer clears, otherwise consolidate toward the bottom and left.
                    compact=sum(sum(yy*w+xx in union for xx in range(w))**2 for yy in range(h))
                    choices.append(((lines,compact,y,-x,len(shape)),slot,x,y))
        if not choices:break
        _,slot,x,y=max(choices)
        result=n.alloc(320);n.call('_ZN7bluzzle11BluzzleGame5PlaceEiNS_4CellE',result,g,slot,x+(y<<32))
        moves.append({'slot':slot,'x':x,'y':y,'after':snapshot()})
        if turn%10==0:print(turn+1,moves[-1]['after']['score'],moves[-1]['after']['stage'],flush=True)
        if n.unpack('<i',g+400)[0]:break
    return {'seed':str(seed),'initial':initial,'moves':moves}


if __name__=='__main__':
    run=generate()
    (ROOT/'Documentation/Reference/session-fixture.json').write_text(json.dumps(run,indent=2),encoding='utf-8')
    print('Native run:',len(run['moves']),'moves; score',run['moves'][-1]['after']['score'])
