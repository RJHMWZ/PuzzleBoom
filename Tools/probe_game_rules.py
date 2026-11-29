"""Produce focused Classic rules fixtures using the supplied native game as an oracle."""
import json
import struct
from pathlib import Path
from extract_reference_rules import NativeImage, ROOT


def probe(name, width, height, tiles, at, color=6, combo=0, grace=0, gold=None, rush=False):
    native = NativeImage(ROOT / 'LocalReference/APK/lib/x86_64/libbluzzle.so')
    game, _ = native.classic_game(width, height, rush=rush)
    native.uc.mem_write(game+360, struct.pack('<H',100))
    for x,y,paint,piece,stone in tiles:
        native.uc.mem_write(game+y*10+x, bytes([8 if stone==2 else 9 if stone==1 else paint+1]))
        native.uc.mem_write(game+120+(y*10+x)*2,struct.pack('<H',piece))
    native.uc.mem_write(game+408,struct.pack('<ii',combo,grace))
    native.uc.mem_write(game+364,struct.pack('<iBBBBi',0,color+1,0,0,0,1))
    native.uc.mem_write(game+376,struct.pack('<iBBBBi',0,1,0,0,0,1))
    if gold is not None:
        native.uc.mem_write(game+576,struct.pack('<iiB3xf',*gold,1,12))
    result = native.alloc(320)
    native.call('_ZN7bluzzle11BluzzleGame5PlaceEiNS_4CellE',result,game,0,at[0]+(at[1]<<32))
    return {'name':name,'rush':rush,'seconds':native.unpack('<f',result+292)[0],'width':width,'height':height,'tiles':[{'x':x,'y':y,'color':c,'id':i,'stone':s} for x,y,c,i,s in tiles],
            'x':at[0],'y':at[1],'color':color,'combo':combo,'grace':grace,'gold':list(gold) if gold else [],
            'points':native.unpack('<i',result+128)[0],'linePoints':native.unpack('<i',result+132)[0],
            'bondPoints':native.unpack('<i',result+136)[0],'colorPoints':native.unpack('<i',result+140)[0],
            'nextCombo':native.unpack('<i',game+408)[0],'nextGrace':native.unpack('<i',game+412)[0],
            'rotations':native.unpack('<i',game+416)[0],'stage':native.unpack('<i',game+568)[0]+1,
            'after':[{'x':x,'y':y,'value':native.read(game+y*10+x,1)[0]} for y in range(height) for x in range(width) if native.read(game+y*10+x,1)!=b'\0']}


if __name__=='__main__':
    row=[(0,0,0,10,0),(1,0,1,11,0),(0,2,5,12,0)]
    cross=[(1,0,0,10,0),(0,1,1,11,0),(2,1,2,12,0),(1,2,3,13,0),(0,0,4,14,0)]
    bond=[(0,0,0,10,0),(0,1,0,10,0),(0,2,0,10,0),(1,1,0,11,0),(2,1,0,11,0)]
    ring=[(x,y,0,10,0) for y in range(2,6) for x in range(1,5) if (x in (1,4) or y in (2,5)) and (x,y)!=(1,2)]
    cases=[probe('single row',3,3,row,(2,0)),probe('cross',3,3,cross,(1,1)),
           probe('bond',4,4,bond,(3,1),color=1),probe('streak clear',3,3,row,(2,0),combo=3,grace=2),
           probe('grace first miss',3,3,[],(0,0),combo=3,grace=2),probe('grace last miss',3,3,[],(0,0),combo=3,grace=0),
           probe('gold row',3,3,row,(2,0),gold=(0,0)),probe('all clear',3,3,row[:2],(2,0)),
           probe('stone first hit',3,3,[(0,0,7,10,2),(1,0,1,11,0),(0,2,5,12,0)],(2,0)),
           probe('stone second hit',3,3,[(0,0,7,10,1),(1,0,1,11,0),(0,2,5,12,0)],(2,0)),
           probe('color symmetry',6,8,ring,(1,2),color=0),
           probe('shape symmetry',6,8,[(x,y,(x+y)%2,i,s) for x,y,c,i,s in ring],(1,2),color=1)]
    cases.extend([probe('Rush single row',3,3,row,(2,0),rush=True),
                  probe('Rush streak',3,3,row,(2,0),combo=3,grace=2,rush=True),
                  probe('Rush gold',3,3,row,(2,0),gold=(0,0),rush=True),
                  probe('Rush all clear',3,3,row[:2],(2,0),rush=True),
                  probe('Rush cross',3,3,cross,(1,1),rush=True)])
    (ROOT/'Documentation/Reference/core-fixtures.json').write_text(json.dumps({'cases':cases},indent=2),encoding='utf-8')
    print(json.dumps([{k:c[k] for k in ['name','points','linePoints','bondPoints','nextCombo','nextGrace','rotations','stage']} for c in cases],indent=2))
