using System.Collections.Generic;
using Bluzzle.Art;
using Bluzzle.Game;
using UnityEngine;

namespace Bluzzle.Presentation
{
    public sealed class BlockVisual
    {
        public readonly Transform Transform;
        public readonly BlockSurface Surface;
        public Color Color;
        public float Gloss,Rim;
        public BlockVisual(GameObject node){Transform=node.transform;Surface=node.GetComponent<BlockSurface>();}
        public void Look(float flash=0,float dim=0,float emission=0,Vector4 sweep=default)
        {if(Transform)Surface.SetLook(Color,Gloss,Rim,sweep,flash,dim,emission,emission>0?new Color(1,.55f,.06f):default);}
    }

    public sealed class BoardView : MonoBehaviour
    {
        private GameTuning tuning;
        private Motion motion;
        private readonly Stack<BlockVisual> pool=new Stack<BlockVisual>();
        private readonly Dictionary<Cell,BlockVisual> blocks=new Dictionary<Cell,BlockVisual>();
        private readonly List<BlockVisual> ghost=new List<BlockVisual>();
        private readonly List<GameObject> surface=new List<GameObject>();
        private readonly Dictionary<int,Transform> tray=new Dictionary<int,Transform>();
        private readonly Stack<Transform> trayRoots=new Stack<Transform>();
        private readonly List<BlockVisual> trayBlocks=new List<BlockVisual>();
        private Transform boardRoot;
        private int width,height,trayCount;
        private float pitch=1;
        private Vector3 offset;
        private float shake;
        private float glint=-100;
        public bool PuzzleTray {get;set;}
        public Color BoardPaint {get;set;}=new Color32(50,50,86,255);
        public float TrayScale=>PuzzleTray?(trayCount>=5?.27f:.32f):.4f;
        public float Pitch=>pitch;
        public int ActiveBlocks=>blocks.Count;
        public void Initialize(GameTuning value,Motion animator){tuning=value;motion=animator;boardRoot=new GameObject("Board visuals").transform;boardRoot.SetParent(transform,false);}
        private GameObject MeshNode(string title,Mesh mesh,Material mat,Transform parent)
        {
            var node=new GameObject(title,typeof(MeshFilter),typeof(MeshRenderer),typeof(BlockSurface));
            node.transform.SetParent(parent,false);node.GetComponent<MeshFilter>().sharedMesh=mesh;node.GetComponent<MeshRenderer>().sharedMaterial=mat;
            return node;
        }
        public BlockVisual Acquire(Color paint,Transform parent=null)
        {
            var item=pool.Count>0?pool.Pop():new BlockVisual(MeshNode("Painted block",tuning.blockMesh,tuning.blockMaterial,transform));
            item.Transform.SetParent(parent?parent:boardRoot,false);item.Transform.gameObject.SetActive(true);
            item.Transform.localScale=Vector3.one;item.Transform.localRotation=Quaternion.identity;
            item.Color=paint;item.Gloss=tuning.visuals.gloss;item.Rim=tuning.visuals.rim;item.Look();return item;
        }
        public void Release(BlockVisual item)
        {
            if(!item.Transform)return;motion.Cancel(item.Transform);item.Transform.gameObject.SetActive(false);
            item.Transform.SetParent(transform,false);pool.Push(item);
        }
        public Color Paint(int index)=>index<tuning.visuals.palette.Length?tuning.visuals.palette[Mathf.Max(0,index)]:new Color32(131,137,159,255);
        public Vector3 Center(Cell cell)=>offset+new Vector3((cell.X-(width-1)*.5f)*pitch,.048f,((height-1)*.5f-cell.Y)*pitch);
        public Cell At(Vector3 world)=>new Cell(Mathf.RoundToInt((world.x-offset.x)/pitch+(width-1)*.5f),Mathf.RoundToInt((height-1)*.5f-(world.z-offset.z)/pitch));
        public Vector3 PieceCenter(Piece piece,Cell origin)=>Center(origin)+new Vector3((piece.Width-1)*pitch*.5f,0,-(piece.Height-1)*pitch*.5f);
        public Cell PieceOrigin(Piece piece,Vector3 center)=>At(center-new Vector3((piece.Width-1)*pitch*.5f,0,-(piece.Height-1)*pitch*.5f));
        public void Layout(int columns,int rows,HashSet<Cell> target=null,float scale=1,Vector3 origin=default,bool frame=true,float dim=0)
        {
            ClearBlocks();ClearPreview();ClearTray();foreach(var node in surface)Destroy(node);surface.Clear();
            width=columns;height=rows;pitch=Mathf.Min(6.4f/columns,8f/rows)*scale;offset=origin;
            if(target==null)
            {
                var backing=MeshNode("Dark board channels",tuning.tileMesh,tuning.blockMaterial,boardRoot);
                backing.transform.localPosition=offset-Vector3.up*.025f;
                backing.transform.localScale=new Vector3(width*pitch/.96f,1,height*pitch/.96f);
                backing.GetComponent<BlockSurface>().SetLook(new Color32(15,15,32,255),0,0,dim:dim);
                backing.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;surface.Add(backing);
            }
            if(target==null&&frame)
            {
                var border=MeshNode("Board frame",tuning.frameMesh,tuning.blockMaterial,boardRoot);
                border.transform.localPosition=offset+new Vector3(0,-.22f,0);
                border.transform.localScale=new Vector3((width*pitch+.48f)/6.48f,1,(height*pitch+.48f)/8.48f);
                border.GetComponent<BlockSurface>().SetLook(tuning.visuals.frame,0,0,dim:dim);surface.Add(border);
            }
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                var cell=new Cell(x,y);if(target!=null&&!target.Contains(cell))continue;
                var tile=MeshNode("Tile "+x+","+y,tuning.tileMesh,tuning.blockMaterial,boardRoot);
                tile.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                tile.transform.localPosition=Center(cell)-Vector3.up*.043f;tile.transform.localScale=new Vector3(pitch,1,pitch);
                tile.GetComponent<BlockSurface>().SetLook(BoardPaint,0,0,dim:dim);surface.Add(tile);
            }
        }
        public void ClearBlocks(){foreach(var block in blocks.Values)Release(block);blocks.Clear();}
        public void Sync(BoardModel model,float time,Placement placed=null,Vector3? dragCenter=null)
        {
            for(int y=0;y<model.Height;y++)for(int x=0;x<model.Width;x++)
            {
                var c=new Cell(x,y);var tile=model[x,y];if(!tile.Occupied)continue;
                if(!blocks.TryGetValue(c,out var block))
                {
                    block=Acquire(Paint(tile.Color));blocks.Add(c,block);block.Transform.localScale=Vector3.one*pitch;
                    var dest=Center(c);block.Transform.localPosition=dest;
                    if(placed!=null&&placed.Placed.Contains(c))
                    {
                        var visual=block;var start=dest+Vector3.up*.45f;
                        if(dragCenter.HasValue)start+=new Vector3((dragCenter.Value.x-dest.x)*.08f,0,0);
                        motion.Animate(visual.Transform,.24f,t=>{float s=Motion.Spring(t);visual.Transform.localPosition=Vector3.LerpUnclamped(start,dest,s);visual.Transform.localScale=new Vector3(1+.08f*Mathf.Sin(t*Mathf.PI),1-.13f*Mathf.Sin(t*Mathf.PI),1+.08f*Mathf.Sin(t*Mathf.PI))*pitch;},()=>{visual.Transform.localPosition=dest;visual.Transform.localScale=Vector3.one*pitch;});
                    }
                }
                block.Look(emission:tile.GoldUntil>time ? .2f+.08f*Mathf.Sin(time*4):0);
            }
        }
        public List<BlockVisual> Detach(IEnumerable<Cell> cells)
        {
            var result=new List<BlockVisual>();foreach(var c in cells)if(blocks.TryGetValue(c,out var b)){blocks.Remove(c);result.Add(b);}return result;
        }
        public List<BlockVisual> DetachCleared(Placement move)
        {
            var result=new List<BlockVisual>();
            foreach(var cell in move.Cleared)
            {
                if(blocks.TryGetValue(cell,out var block))blocks.Remove(cell);
                else{block=Acquire(Paint(move.Removed[cell].Color));block.Transform.localPosition=Center(cell);block.Transform.localScale=Vector3.one*pitch;}
                result.Add(block);
            }
            return result;
        }
        public void Flip(FlipModel model)
        {
            ClearBlocks();for(int y=0;y<model.Height;y++)for(int x=0;x<model.Width;x++)if(model[x,y])
            {var c=new Cell(x,y);var b=Acquire(Paint(1));b.Transform.localPosition=Center(c);b.Transform.localScale=Vector3.one*pitch;blocks.Add(c,b);}
        }
        public void ShowPuzzle(PuzzleModel model)
        {
            ClearBlocks();foreach(var entry in model.Placed)foreach(var c in model.Pieces[entry.Key].Cells)
            {var n=c+entry.Value;var b=Acquire(Paint(model.Pieces[entry.Key].Color));b.Transform.localPosition=Center(n);b.Transform.localScale=Vector3.one*pitch;blocks.Add(n,b);}
        }
        public void ClearTray()
        {
            foreach(var b in trayBlocks)Release(b);trayBlocks.Clear();foreach(var t in tray.Values)if(t){motion.Cancel(t);t.gameObject.SetActive(false);trayRoots.Push(t);}tray.Clear();
        }
        public void ShowTray(Piece[] pieces,bool pop=true)
        {
            ClearTray();trayCount=pieces.Length;for(int slot=0;slot<pieces.Length;slot++)
            {
                if(pieces[slot]==null)continue;var piece=pieces[slot];
                var root=trayRoots.Count>0?trayRoots.Pop():new GameObject("Tray "+slot).transform;root.SetParent(transform,false);root.gameObject.SetActive(true);root.localRotation=Quaternion.identity;
                root.localPosition=SlotCenter(slot,pieces.Length);root.localScale=Vector3.one*TrayScale;tray.Add(slot,root);
                foreach(var c in piece.Cells)
                {var b=Acquire(Paint(piece.Color),root);b.Transform.localPosition=new Vector3(c.X-(piece.Width-1)*.5f,0,(piece.Height-1)*.5f-c.Y);trayBlocks.Add(b);}
                if(pop){float delay=slot*.06f;motion.Animate(root,.28f,t=>{if(root)root.localScale=Vector3.one*(TrayScale*Motion.Back(t));},delay:delay);}
            }
        }
        public Vector3 SlotCenter(int slot,int count)
        {
            if(!PuzzleTray)return new Vector3(count==1?0:(slot-(count-1)*.5f)*2.33f,-.1f,-5.46f);
            int columns=count<5?count:(count+1)/2,row=slot/columns,column=slot%columns;
            int rowCount=row==0?columns:count-columns;
            return new Vector3((column-(rowCount-1)*.5f)*1.72f,-.1f,-5.18f+(count>=5?1f-row*1.56f:0));
        }
        public Transform Tray(int slot)=>tray.TryGetValue(slot,out var item)?item:null;
        public int HitTray(Vector3 point,Piece[] pieces)
        {
            int best=-1;float distance=float.MaxValue;
            for(int i=0;i<pieces.Length;i++)
            {if(pieces[i]==null||!tray.ContainsKey(i))continue;var p=tray[i].position;float dx=Mathf.Abs(point.x-p.x),dz=Mathf.Abs(point.z-p.z);if(dx<Mathf.Max(.8f,pieces[i].Width*.23f)&&dz<Mathf.Max(.65f,pieces[i].Height*.23f)&&dx+dz<distance){distance=dx+dz;best=i;}}
            return best;
        }
        public void Preview(Piece piece,Cell origin,bool valid,HashSet<Cell> lines)
        {
            ClearPreview();if(piece==null)return;
            foreach(var c in piece.Cells)
            {var b=Acquire(valid?Color.Lerp(Paint(piece.Color),Color.white,.2f):new Color(.7f,.15f,.2f));b.Transform.localPosition=Center(c+origin);b.Transform.localScale=new Vector3(.98f,.08f,.98f)*pitch;b.Look(dim:.25f);ghost.Add(b);}
            foreach(var entry in blocks)entry.Value.Look(dim:lines.Count>0&&!lines.Contains(entry.Key) ? .3f:0,flash:lines.Contains(entry.Key) ? .14f:0);
        }
        public void ClearPreview(){foreach(var b in ghost)Release(b);ghost.Clear();foreach(var b in blocks.Values)b.Look();}
        public void Kick(float amount){shake=Mathf.Max(shake,amount);}
        public void Sweep(){glint=-4;}
        public void GoldLook(Cell cell,bool active,float phase)
        {if(blocks.TryGetValue(cell,out var block)){if(active)block.Surface.SetLook(Color.Lerp(block.Color,new Color(1,.94f,.63f),.7f),block.Gloss,block.Rim,emission:.35f+.1f*Mathf.Sin(phase*4),emissionColor:new Color(1,.58f,.07f));else block.Look();}}
        private void LateUpdate()
        {
            if(shake>0){shake=Mathf.MoveTowards(shake,0,Time.unscaledDeltaTime*.8f);boardRoot.localPosition=new Vector3(Mathf.Sin(Time.unscaledTime*75),0,Mathf.Sin(Time.unscaledTime*91))*(shake*.075f);}
            else if(boardRoot)boardRoot.localPosition=Vector3.zero;
            if(glint>-99){glint+=Time.deltaTime*9;foreach(var b in blocks.Values)b.Look(sweep:new Vector4(glint,.2f,.3f,0));if(glint>5){glint=-100;foreach(var b in blocks.Values)b.Look();}}
        }
        private void OnDestroy(){motion?.Cancel(transform);}
    }
}
