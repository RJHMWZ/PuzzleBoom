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
        public readonly MeshRenderer Renderer;
        public Color Color;
        public float Gloss,Rim;
        internal int FractureTurns;
        internal float ClearDelay;
        public readonly MeshFilter Filter;
        private bool gold;
        private float goldEmission,flash,dim,emission,previewDim,previewFlash;
        private Vector4 glint,clearPreview;
        public BlockVisual(GameObject node){Transform=node.transform;Surface=node.GetComponent<BlockSurface>();Renderer=node.GetComponent<MeshRenderer>();Filter=node.GetComponent<MeshFilter>();}
        public void Look(float flash=0,float dim=0,float emission=0,Vector4 sweep=default)
        {this.flash=flash;this.dim=dim;this.emission=emission;glint=sweep;Apply();}
        public void ResetLook(){Surface.ClearInlay();Surface.Shatter(0);Surface.Accent(0);FractureTurns=0;ClearDelay=0;gold=false;goldEmission=flash=dim=emission=previewDim=previewFlash=0;glint=clearPreview=default;Apply();}
        public void Preview(float dim=0,float flash=0){previewDim=dim;previewFlash=flash;Apply();}
        public void ClearLinePreview(Vector4 value){clearPreview=value;Apply();}
        public void Sweep(Vector4 value){glint=value;Apply();}
        public void Gold(bool active,float phase)
        {gold=active;goldEmission=active?.10f:0;Apply();}
        private void Apply()
        {
            if(!Transform)return;
            float glow=Mathf.Max(emission,goldEmission);
            Surface.SetLook(gold?UnityEngine.Color.Lerp(Color,new Color(1,.94f,.63f),.7f):Color,Gloss,Rim,glint,
                Mathf.Max(flash,previewFlash),Mathf.Max(dim,previewDim),glow,glow>0?new Color(1,.55f,.06f):default,clearPreview);
        }
    }

    public sealed class BoardView : MonoBehaviour
    {
        private GameTuning tuning;
        private Motion motion;
        private readonly Stack<BlockVisual> pool=new Stack<BlockVisual>();
        private readonly Dictionary<Cell,BlockVisual> blocks=new Dictionary<Cell,BlockVisual>();
        private readonly Dictionary<Cell,BlockVisual> flipTurns=new Dictionary<Cell,BlockVisual>();
        private readonly List<BlockVisual> ghost=new List<BlockVisual>();
        private readonly List<GameObject> surface=new List<GameObject>();
        private readonly Stack<GameObject> surfacePool=new Stack<GameObject>();
        private readonly Dictionary<int,Transform> tray=new Dictionary<int,Transform>();
        private readonly Stack<Transform> trayRoots=new Stack<Transform>();
        private readonly List<BlockVisual> trayBlocks=new List<BlockVisual>();
        private Transform boardRoot;
        private int width,height,trayCount;
        private float pitch=1;
        private Vector3 offset;
        private float glint=-100;
        private readonly List<BlockVisual> previewTargets=new List<BlockVisual>();
        private readonly HashSet<Cell> previewLineCells=new HashSet<Cell>();
        private readonly Dictionary<Cell,BlockSurface> floorTiles=new Dictionary<Cell,BlockSurface>();
        private int markedSlot=-1;
        private Vector2Int patternOrigin,patternSize;
        private int plateIndex=-1;
        private bool mosaicRevealing;
        public const float MosaicSeatSeconds=.20f;
        private static readonly Cell[] AdjacentCells={new Cell(-1,0),new Cell(1,0),new Cell(0,-1),new Cell(0,1)};
        private readonly Dictionary<Cell,Cell> mosaicParents=new Dictionary<Cell,Cell>();
        private static Vector4 SymbolUV(int index)
        {
            var r=GameTuning.SymbolRegion(index);
            return new Vector4(r.center.x,r.center.y,r.width,r.height);
        }
        private Material dragMaterial;
        public int PreviewLineCount=>previewLineCells.Count;
        private readonly List<Cell> staleCells=new List<Cell>();
        private readonly Dictionary<int,Piece> trayPieces=new Dictionary<int,Piece>();
        private readonly Dictionary<int,Cell[]> trayShapes=new Dictionary<int,Cell[]>();
        private readonly Dictionary<int,Vector3> trayCenters=new Dictionary<int,Vector3>();
        private readonly Dictionary<int,List<BlockVisual>> slotBlocks=new Dictionary<int,List<BlockVisual>>();
        private readonly Stack<List<BlockVisual>> slotBlockLists=new Stack<List<BlockVisual>>();
        public bool Paused {get;set;}
        public bool ReducedMotion {get;set;}
        public bool PuzzleTray {get;set;}
        public Color BoardPaint {get;set;}=new Color32(220,230,208,255);
        private float trayScale=.45f;
        public float TrayScale=>trayScale;
        public int PlacementPreviewCount=>ghost.Count;
        private Camera mainCamera;
        public float Pitch=>pitch;
        internal Vector3 BlockSize=>tuning.blockMesh.bounds.size;
        public int ActiveBlocks=>blocks.Count;
        public Transform BoardRoot=>boardRoot;
        public Vector3 BoardCenter=>offset+Vector3.up*PlayfieldMetrics.PlaneHeight;
        public string LayoutKey=>"Board "+width+"x"+height+(PuzzleTray?" Puzzle":"");
        public void Initialize(GameTuning value,Motion animator){tuning=value;motion=animator;mainCamera=GetComponent<BluzzleSession>()?.Camera;boardRoot=new GameObject("Board visuals").transform;boardRoot.SetParent(transform,false);}
        private GameObject MeshNode(string title,Mesh mesh,Material mat,Transform parent)
        {
            var node=new GameObject(title,typeof(MeshFilter),typeof(MeshRenderer),typeof(BlockSurface));
            node.transform.SetParent(parent,false);node.GetComponent<MeshFilter>().sharedMesh=mesh;node.GetComponent<MeshRenderer>().sharedMaterial=mat;
            var renderer=node.GetComponent<MeshRenderer>();
            renderer.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
            renderer.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
            return node;
        }
        private GameObject SurfaceNode(string title,Mesh mesh,bool castsShadow=false)
        {
            var node=surfacePool.Count>0?surfacePool.Pop():MeshNode(title,mesh,tuning.blockMaterial,boardRoot);
            node.GetComponent<BlockSurface>().ClearInlay();node.name=title;node.GetComponent<MeshFilter>().sharedMesh=mesh;
            node.GetComponent<MeshRenderer>().shadowCastingMode=castsShadow?UnityEngine.Rendering.ShadowCastingMode.On:UnityEngine.Rendering.ShadowCastingMode.Off;
            node.transform.localRotation=Quaternion.identity;node.SetActive(true);surface.Add(node);return node;
        }
        public BlockVisual Acquire(Color paint,Transform parent=null)
        {
            var item=pool.Count>0?pool.Pop():new BlockVisual(MeshNode("Painted block",tuning.blockMesh,tuning.blockMaterial,transform));
            item.Transform.SetParent(parent?parent:boardRoot,false);item.Transform.gameObject.SetActive(true);
            item.Transform.localScale=Vector3.one;item.Transform.localRotation=Quaternion.identity;
            item.Renderer.sharedMaterial=tuning.blockMaterial;item.Renderer.receiveShadows=true;
            item.Renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
            item.Color=paint;item.Gloss=tuning.visuals.gloss;item.Rim=tuning.visuals.rim;item.ResetLook();return item;
        }
        public void Release(BlockVisual item)
        {
            if(!item.Transform)return;
            item.Transform.gameObject.SetActive(false);
            item.Filter.sharedMesh=tuning.blockMesh;
            item.Renderer.sharedMaterial=tuning.blockMaterial;item.Renderer.receiveShadows=true;motion.Cancel(item.Transform);
            item.Transform.SetParent(transform,false);pool.Push(item);
        }
        public Color Paint(int index)=>index<tuning.visuals.palette.Length?tuning.visuals.palette[Mathf.Max(0,index)]:new Color32(131,137,159,255);
        public Vector3 Center(Cell cell)=>offset+new Vector3((cell.X-(width-1)*.5f)*pitch,.048f,((height-1)*.5f-cell.Y)*pitch);
        public Cell At(Vector3 world)=>new Cell(Mathf.RoundToInt((world.x-offset.x)/pitch+(width-1)*.5f),Mathf.RoundToInt((height-1)*.5f-(world.z-offset.z)/pitch));
        public Vector3 PieceCenter(Piece piece,Cell origin)=>Center(origin)+new Vector3((piece.Width-1)*pitch*.5f,0,-(piece.Height-1)*pitch*.5f);
        public Cell PieceOrigin(Piece piece,Vector3 center)=>At(center-new Vector3((piece.Width-1)*pitch*.5f,0,-(piece.Height-1)*pitch*.5f));
        public void Layout(int columns,int rows,HashSet<Cell> target=null,float scale=1,Vector3 origin=default,bool frame=true,float dim=0,int puzzleLevel=0)
        {
            motion.Cancel(boardRoot);
            ClearBlocks();ClearPreview();ClearTray();floorTiles.Clear();glint=-100;boardRoot.localPosition=Vector3.zero;foreach(var node in surface){node.SetActive(false);surfacePool.Push(node);}surface.Clear();
            width=columns;height=rows;
            plateIndex=target!=null&&puzzleLevel>0?tuning.PlateIndex(puzzleLevel):-1;
            int minX=0,minY=0,maxX=width-1,maxY=height-1;
            if(target!=null&&target.Count>0)
            {
                minX=minY=int.MaxValue;maxX=maxY=int.MinValue;
                foreach(var c in target){minX=Mathf.Min(minX,c.X);minY=Mathf.Min(minY,c.Y);maxX=Mathf.Max(maxX,c.X);maxY=Mathf.Max(maxY,c.Y);}
            }
            patternOrigin=new Vector2Int(minX,minY);patternSize=new Vector2Int(maxX-minX+1,maxY-minY+1);
            pitch=Mathf.Min(6.4f/(maxX-minX+1),8f/(maxY-minY+1))*scale;offset=origin;
            if(mainCamera)
            {
                var rect=PlayfieldMetrics.BoardRect(mainCamera);
                var low=PlayfieldMetrics.OnPlane(mainCamera,new Vector2(rect.xMin,rect.yMin));
                var high=PlayfieldMetrics.OnPlane(mainCamera,new Vector2(rect.xMax,rect.yMax));
                // Reserve room for the beveled frame and the visible height of solid tiles.
                pitch=Mathf.Min((high.x-low.x)/(maxX-minX+1+.6f),(high.z-low.z)/(maxY-minY+1+.6f))*scale;
                offset=(low+high)*.5f-new Vector3((minX+maxX-width+1)*pitch*.5f,0,(height-1-minY-maxY)*pitch*.5f);
                offset.y=0;
            }
            if(target==null)
            {
                var backing=SurfaceNode("Dark board channels",tuning.tileMesh);
                backing.transform.localPosition=offset-Vector3.up*.025f;
                backing.transform.localScale=new Vector3(width*pitch/.96f,1,height*pitch/.96f);
                backing.GetComponent<BlockSurface>().SetLook(new Color32(169,190,154,255),0,0,dim:dim);
            }
            if(target==null&&frame)
            {
                var border=SurfaceNode("Board frame",tuning.frameMesh,true);
                border.transform.localPosition=offset+new Vector3(0,-.22f,0);
                border.transform.localScale=new Vector3((width*pitch+.48f)/6.48f,1,(height*pitch+.48f)/8.48f);
                border.GetComponent<BlockSurface>().SetLook(tuning.visuals.frame,0,0,dim:dim);
            }
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                var cell=new Cell(x,y);if(target!=null&&!target.Contains(cell))continue;
                var tile=SurfaceNode("Tile "+x+","+y,tuning.tileMesh);
                tile.transform.localPosition=Center(cell)-Vector3.up*.043f;tile.transform.localScale=new Vector3(pitch,1,pitch);
                var skin=tile.GetComponent<BlockSurface>();skin.SetLook(BoardPaint,0,0,dim:dim);
                floorTiles[cell]=skin;
                if(plateIndex>=0)PaintPuzzleCell(skin,cell,tuning.puzzleGuideInk,tuning.puzzleGuideTint);
            }
            ApplySceneLayout();
        }
        private void ApplySceneLayout()
        {var session=GetComponent<BluzzleSession>();if(session&&session.Presentation)session.Presentation.Apply(LayoutKey,boardRoot);}
        public void ClearBlocks()
        {
            motion.Cancel(boardRoot);
            mosaicRevealing=false;
            mosaicParents.Clear();
            ClearFloorAccents();
            FinishFlipTurns();
            foreach(var block in blocks.Values)Release(block);
            blocks.Clear();
        }
        public void Sync(BoardModel model,float time,Placement placed=null,Vector3? dragCenter=null,bool entrance=false)
        {
            for(int y=0;y<model.Height;y++)for(int x=0;x<model.Width;x++)
            {
                var c=new Cell(x,y);var tile=model[x,y];if(!tile.Occupied)continue;
                if(!blocks.TryGetValue(c,out var block))
                {
                    block=Acquire(Paint(tile.Color));blocks.Add(c,block);block.Transform.localScale=Vector3.one*pitch;
                    var dest=Center(c);block.Transform.localPosition=dest;
                    if(!ReducedMotion&&(entrance||placed!=null&&placed.Placed.Contains(c)))
                    {
                        var visual=block;
                        var start=dest+Vector3.up*(pitch*(entrance?.17f:.08f));
                        visual.Transform.localPosition=start;
                        float delay=entrance?Mathf.Min(x*.012f+y*.004f,.09f):0;
                        motion.Animate(visual.Transform,.17f,t=>visual.Transform.localPosition=Vector3.Lerp(start,dest,Motion.Cubic(t)),()=>visual.Transform.localPosition=dest,delay);
                    }
                }
                block.Gold(tile.GoldUntil>time,time);
            }
        }
        public List<BlockVisual> DetachCleared(Placement move)
        {
            var result=new List<BlockVisual>();
            foreach(var cell in move.Cleared)
            {
                if(blocks.TryGetValue(cell,out var block))blocks.Remove(cell);
                else{block=Acquire(Paint(move.Removed[cell].Color));block.Transform.localPosition=Center(cell);block.Transform.localScale=Vector3.one*pitch;}
                bool horizontal=move.FullRows.Contains(cell.Y),vertical=move.FullColumns.Contains(cell.X);
                int distance=10;
                foreach(var landing in move.Placed)
                {
                    if(horizontal&&cell.Y==landing.Y)distance=Mathf.Min(distance,Mathf.Abs(cell.X-landing.X));
                    if(vertical&&cell.X==landing.X)distance=Mathf.Min(distance,Mathf.Abs(cell.Y-landing.Y));
                }
                block.ClearDelay=(horizontal||vertical)?distance*.010f:.103f;
                MarkFracture(block,cell);
                float strength=move.Lines>=2?tuning.rushAfterglow:tuning.rushAfterglow*.72f;
                PulseFloor(cell,SurfaceAccent.AmberRing,strength,block.ClearDelay+.12f);
                result.Add(block);
            }
            return result;
        }
        public void Flip(FlipModel model)
        {
            FinishFlipTurns();
            ClearFloorAccents();
            for(int y=0;y<model.Height;y++)for(int x=0;x<model.Width;x++)
            {
                var cell=new Cell(x,y);
                bool exists=blocks.TryGetValue(cell,out var block);
                if(floorTiles.TryGetValue(cell,out var floorSkin))floorSkin.Inlay(SymbolUV(4),.32f,Color.white);
                if(!model[x,y])
                {
                    if(exists){blocks.Remove(cell);Release(block);}
                    continue;
                }
                if(exists)continue;
                block=Acquire(Paint(1));
                blocks.Add(cell,block);
                SetFlipRest(block,cell,true);
            }
        }

        public void TurnStamp(FlipModel model,Piece stamp,Cell origin)
        {
            if(ReducedMotion){Flip(model);return;}
            for(int i=0;i<stamp.Cells.Length;i++)
            {
                var cell=stamp.Cells[i]+origin;
                bool lit=model[cell.X,cell.Y];
                if(flipTurns.TryGetValue(cell,out var tile))motion.Cancel(tile.Transform);
                else if(!blocks.TryGetValue(cell,out tile))tile=Acquire(BoardPaint);

                flipTurns[cell]=tile;
                if(lit)blocks[cell]=tile;else blocks.Remove(cell);
                SetFlipRest(tile,cell,!lit);
                tile.Renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;

                float delay=Mathf.Min(.065f,i*.015f);
                float life=Mathf.Max(.18f,tuning.flipTurnSeconds);
                PulseFloor(cell,SurfaceAccent.LeafRing,.92f,delay+life*.46f);
                motion.Animate(tile.Transform,life,t=>TurnTile(tile,cell,lit,t),()=>
                {
                    flipTurns.Remove(cell);
                    if(lit)SetFlipRest(tile,cell,true);else Release(tile);
                },delay,useScaledTime:true);
            }
        }

        public void BloomFlip(Cell[] stampCells,bool immediate=false)
        {
            motion.Cancel(boardRoot);
            var origin=Vector2.zero;
            foreach(var cell in stampCells)origin+=new Vector2(cell.X,cell.Y);
            origin/=stampCells.Length;
            var sunlight=new Color32(238,238,204,255);
            var sage=new Color32(210,225,194,255);
            float reach=new Vector2(width-1,height-1).magnitude;
            void PaintBloom(float time)
            {
                foreach(var entry in floorTiles)
                {
                    var cell=entry.Key;
                    var tile=entry.Value;
                    float distance=Vector2.Distance(new Vector2(cell.X,cell.Y),origin)/reach;
                    float start=.48f*distance;
                    float wash=Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,start+.42f,time));
                    float shade=.5f+.5f*Mathf.InverseLerp(1,0,distance);
                    tile.Inlay(SymbolUV(4),Mathf.Lerp(.32f,.035f,wash),Color.white);
                    tile.SetLook(Color.Lerp(BoardPaint,Color.Lerp(sage,sunlight,shade),wash),0,0);
                }
            }
            if(immediate||ReducedMotion)PaintBloom(1);
            else motion.Animate(boardRoot,tuning.flipBloomSeconds,PaintBloom,delay:tuning.flipTurnSeconds*.80f);
        }

        private void TurnTile(BlockVisual tile,Cell cell,bool lit,float t)
        {
            float time=Mathf.SmoothStep(0,1,t);
            bool after=t>=.5f;
            bool faceLit=after?lit:!lit;
            float angle=after?180*(1-time):-180*time;
            float lift=Mathf.Sin(Mathf.PI*time);
            float swap=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.76f,t));
            float thickness=Mathf.Lerp(lit?.12f:1,lit?1:.12f,swap);
            float footprint=1-.15f*lift;
            var pose=Quaternion.AngleAxis(angle,Vector3.right);
            var pivot=Vector3.up*(BlockSize.y*pitch*thickness*.5f);
            tile.Transform.localScale=pitch*new Vector3(footprint,thickness,footprint);
            tile.Transform.localRotation=pose;
            tile.Transform.localPosition=Center(cell)+pivot+Vector3.up*(pitch*.29f*lift)-pose*pivot;
            PaintFlipFace(tile,faceLit);
            tile.Surface.Accent(.13f*lift,time,SurfaceAccent.Glaze);
        }

        private void PaintFlipFace(BlockVisual tile,bool lit)
        {
            tile.Color=lit?Paint(1):BoardPaint;
            tile.Look();
            tile.Surface.Inlay(SymbolUV(lit?3:4),lit?.95f:.66f,Color.white);
        }

        private void SetFlipRest(BlockVisual tile,Cell cell,bool lit)
        {
            tile.Transform.localPosition=Center(cell);
            tile.Transform.localRotation=Quaternion.identity;
            tile.Transform.localScale=pitch*new Vector3(1,lit?1:.12f,1);
            tile.Surface.Accent(0);
            PaintFlipFace(tile,lit);
            tile.Renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
        }

        private void FinishFlipTurns()
        {
            foreach(var entry in flipTurns)
            {
                var tile=entry.Value;
                motion.Cancel(tile.Transform);
                if(blocks.ContainsKey(entry.Key))SetFlipRest(tile,entry.Key,true);else Release(tile);
            }
            flipTurns.Clear();
        }

        private void PulseFloor(Cell cell,SurfaceAccent kind,float strength,float delay)
        {
            if(ReducedMotion||strength<=0||!floorTiles.TryGetValue(cell,out var skin))return;
            motion.Cancel(skin);
            skin.Accent(0);
            motion.Animate(skin,.38f,t=>
            {
                float envelope=1-Mathf.SmoothStep(.39f,1,t);
                skin.Accent(strength*envelope,t,kind);
            },()=>skin.Accent(0),delay,useScaledTime:true);
        }

        private void ClearFloorAccents()
        {
            foreach(var skin in floorTiles.Values)
            {
                motion.Cancel(skin);
                skin.Accent(0);
            }
        }
        private void PaintPuzzleCell(BlockSurface surface,Cell cell,float amount,Color tint)
        {
            var plate=tuning.plates[plateIndex];
            var relative=new Vector2(cell.X-patternOrigin.x+.5f-patternSize.x*.5f,patternSize.y*.5f-(cell.Y-patternOrigin.y+.5f));
            surface.Inlay(plate.TransferUV(plateIndex,relative,patternSize),amount,tint*plate.tint,plateIndex);
        }

        private void PaintPlate(float amount)
        {
            foreach(var pair in blocks)PaintPuzzleCell(pair.Value.Surface,pair.Key,amount,Color.white);
        }
        public void ShowPuzzle(PuzzleModel model,int placedSlot=-1,int liftedSlot=-1)
        {
            // Placement/undo changes only a few cells; preserve the rest of the assembled puzzle.
            staleCells.Clear();
            foreach(var cell in blocks.Keys)
            {
                bool used=false;
                foreach(var entry in model.Placed)
                {if(entry.Key==liftedSlot)continue;foreach(var c in model.Pieces[entry.Key].Cells)if(c+entry.Value==cell){used=true;break;}if(used)break;}
                if(!used)staleCells.Add(cell);
            }
            foreach(var cell in staleCells){Release(blocks[cell]);blocks.Remove(cell);}
            foreach(var entry in model.Placed)
            {
                if(entry.Key==liftedSlot)continue;
                foreach(var c in model.Pieces[entry.Key].Cells)
                {
                    var n=c+entry.Value;var paint=Paint(model.Pieces[entry.Key].Color);
                    if(blocks.TryGetValue(n,out var b)){if(b.Color!=paint){b.Color=paint;b.ResetLook();}continue;}
                    b=Acquire(paint);b.Transform.localPosition=Center(n);b.Transform.localScale=Vector3.one*pitch;blocks.Add(n,b);
                    if(entry.Key==placedSlot&&!ReducedMotion)
                    {
                        SeatPuzzleTile(b);
                    }
                }
            }
            if(!model.Solved)
            {
                if(plateIndex>=0)PaintPlate(tuning.unfinishedInk);
                return;
            }

            if(ReducedMotion||!Application.isPlaying||placedSlot<0)
                RevealMosaic(1,null,0);
            else StartMosaicReveal(model,placedSlot);
        }
        private void SeatPuzzleTile(BlockVisual tile)
        {
            var pose=tile.Transform;
            var rest=pose.localPosition;
            pose.localPosition=rest+Vector3.up*(.14f*pitch);
            motion.Animate(pose,MosaicSeatSeconds,t=>
            {
                float approach=Mathf.Clamp01(t/.48f);
                pose.localPosition=rest+Vector3.up*(.14f*pitch*(1-approach*approach));
                float seat=Mathf.Sin(Mathf.PI*Mathf.InverseLerp(.42f,1,t));
                pose.localScale=pitch*new Vector3(1,1-.15f*seat,1);
                // The finishing coat takes ownership after the tiles touch down.
                if(t<.70f)tile.Surface.Accent(.23f*seat,t,SurfaceAccent.Glaze);
                else if(!mosaicRevealing)tile.Surface.Accent(0);
            },useScaledTime:true);
        }

        private void StartMosaicReveal(PuzzleModel puzzle,int lastSlot)
        {
            // Each wave front advances by one shared edge, even on narrow or concave shapes.
            var distances=new Dictionary<Cell,int>();
            var queue=new Queue<Cell>();
            mosaicParents.Clear();
            foreach(var offset in puzzle.Pieces[lastSlot].Cells)
            {
                var cell=puzzle.Placed[lastSlot]+offset;
                distances.Add(cell,0);
                mosaicParents.Add(cell,cell);
                queue.Enqueue(cell);
            }
            int furthest=0;
            while(queue.Count>0)
            {
                var cell=queue.Dequeue();
                int next=distances[cell]+1;
                foreach(var direction in AdjacentCells)
                {
                    var neighbor=cell+direction;
                    if(!puzzle.Target.Contains(neighbor)||distances.ContainsKey(neighbor))continue;
                    distances.Add(neighbor,next);
                    mosaicParents.Add(neighbor,cell);
                    queue.Enqueue(neighbor);
                    furthest=next;
                }
            }
            if(plateIndex>=0)PaintPlate(tuning.unfinishedInk);
            mosaicRevealing=true;
            motion.Cancel(boardRoot);
            motion.Animate(boardRoot,tuning.mosaicBloomSeconds,t=>RevealMosaic(t,distances,furthest),
                delay:MosaicSeatSeconds,useScaledTime:true);
        }

        public bool TryMosaicAnchor(Vector2 plateSpot,out Cell cell,out Vector2 offsetInCell)
        {
            var relative=(plateSpot-Vector2.one*.5f);
            relative=Vector2.Scale(relative,patternSize);
            if(plateIndex>=0)
            {
                var plate=tuning.plates[plateIndex];
                relative=relative*plate.scale+plate.offsetInCells;
            }
            var at=new Vector2(patternSize.x*.5f+relative.x,patternSize.y*.5f-relative.y);
            var local=Vector2Int.FloorToInt(at);
            cell=new Cell(patternOrigin.x+local.x,patternOrigin.y+local.y);
            offsetInCell=new Vector2(at.x-local.x-.5f,local.y+.5f-at.y);
            return blocks.ContainsKey(cell)&&Mathf.Abs(offsetInCell.x)<.44f&&Mathf.Abs(offsetInCell.y)<.44f;
        }

        public Vector3 MosaicSurface(Cell cell,Vector2 offsetInCell)
        {
            float height=blocks.TryGetValue(cell,out var tile)?tile.Transform.localScale.y:Pitch;
            return Center(cell)+new Vector3(offsetInCell.x*Pitch,
                height*tuning.blockMesh.bounds.max.y,offsetInCell.y*Pitch);
        }

        public Cell[] MosaicRoute(Cell cell)
        {
            var route=new List<Cell>{cell};
            while(mosaicParents.TryGetValue(cell,out var parent)&&parent!=cell)
            {
                route.Add(parent);
                cell=parent;
            }
            if(route.Count==1)
            {
                foreach(var direction in AdjacentCells)
                {
                    var neighbor=cell+direction;
                    if(!blocks.ContainsKey(neighbor))continue;
                    route.Add(neighbor);
                    break;
                }
            }
            route.Reverse();
            return route.ToArray();
        }

        private void RevealMosaic(float t,Dictionary<Cell,int> distances,int furthest)
        {
            float window=Mathf.Clamp(tuning.revealSeconds/tuning.mosaicBloomSeconds,.15f,1);
            foreach(var entry in blocks)
            {
                var cell=entry.Key;
                int distance=distances!=null&&distances.TryGetValue(cell,out int steps)?steps:furthest;
                float start=distance/(float)Mathf.Max(1,furthest)*(1-window);
                float wash=t>=1?1:Mathf.InverseLerp(start,start+window,t);
                float eased=Mathf.SmoothStep(0,1,wash);
                float glow=4*eased*(1-eased);
                var tile=entry.Value;
                if(plateIndex>=0)PaintPuzzleCell(tile.Surface,cell,Mathf.Lerp(tuning.unfinishedInk,1,eased),Color.white);
                tile.Transform.localPosition=Center(cell)+Vector3.up*(pitch*.027f*glow);
                tile.Transform.localScale=pitch*new Vector3(1,Mathf.Lerp(1,.59f,eased),1);
                tile.Gloss=tuning.visuals.gloss+tuning.mosaicGlaze*(.25f*eased+.45f*glow);
                tile.Look();
                tile.Surface.Accent(tuning.mosaicGlaze*glow,wash,SurfaceAccent.Glaze);
            }
            if(t>=1)mosaicRevealing=false;
        }

        public void ClearTray()
        {
            foreach(var b in trayBlocks)Release(b);trayBlocks.Clear();foreach(var t in tray.Values)if(t){motion.Cancel(t);t.gameObject.SetActive(false);trayRoots.Push(t);}tray.Clear();
            foreach(var list in slotBlocks.Values){list.Clear();slotBlockLists.Push(list);}
            trayPieces.Clear();trayShapes.Clear();slotBlocks.Clear();trayCenters.Clear();
        }
        public void ShowTray(Piece[] pieces,bool pop=true,Piece[] puzzlePieces=null,int liftedSlot=-1)
        {
            if(trayCount!=pieces.Length)ClearTray();trayCount=pieces.Length;
            int visible=0;
            for(int slot=0;slot<pieces.Length;slot++)
                if(pieces[slot]!=null&&slot!=liftedSlot)visible++;

            float previousScale=trayScale;
            trayScale=PuzzleTray?(trayCount>=5?.38f:.55f):.58f;
            int columns=PuzzleTray&&trayCount>=5?(trayCount+1)/2:Mathf.Max(1,trayCount);
            if(mainCamera)
            {
                var safe=PlayfieldMetrics.SafeRect(mainCamera);float u=PlayfieldMetrics.Unit(mainCamera);
                var left=PlayfieldMetrics.OnPlane(mainCamera,new Vector2(safe.xMin+44*u,safe.yMin+300*u));
                var right=PlayfieldMetrics.OnPlane(mainCamera,new Vector2(safe.xMax-44*u,safe.yMin+300*u));
                float slotWidth=(right.x-left.x)/columns;
                float halfBand=(trayCount>=5?51:106)*u;
                var bandLow=PlayfieldMetrics.OnPlane(mainCamera,new Vector2(safe.center.x,safe.yMin+300*u-halfBand));
                var bandHigh=PlayfieldMetrics.OnPlane(mainCamera,new Vector2(safe.center.x,safe.yMin+300*u+halfBand));
                float slotHeight=bandHigh.z-bandLow.z;
                // Reserve room for every puzzle piece at any quarter turn, including pieces already placed.
                foreach(var piece in puzzlePieces??pieces)
                {
                    if(piece==null)continue;
                    int width=piece.Width;
                    int height=piece.Height;
                    if(PuzzleTray)width=height=Mathf.Max(width,height);
                    trayScale=Mathf.Min(trayScale,slotWidth*.80f/width,slotHeight/height);
                }
            }
            bool scaleChanged=!Mathf.Approximately(previousScale,trayScale);
            int visibleIndex=0;
            for(int slot=0;slot<pieces.Length;slot++)
            {
                var piece=pieces[slot];
                if(piece==null)
                {
                    RemoveTraySlot(slot);
                    continue;
                }
                // A piece picked up from the board doesn't enter the tray layout until it is returned.
                var center=slot==liftedSlot?Vector3.zero:SlotCenter(visibleIndex++,visible);
                var offset=TrayVisualOffset(piece);
                bool moved=!trayCenters.TryGetValue(slot,out var oldCenter)||oldCenter!=center;
                bool unchanged=trayPieces.TryGetValue(slot,out var previous)&&ReferenceEquals(previous,piece)&&trayShapes[slot]==piece.Cells;
                if(unchanged)
                {
                    trayCenters[slot]=center;
                    if(moved||scaleChanged)SettleTraySlot(slot,center-offset*TrayScale);
                    continue;
                }
                var rest=center-offset*TrayScale;
                var position=rest;
                var scale=Vector3.one*TrayScale;
                if(PuzzleTray&&!pop&&!moved&&tray.TryGetValue(slot,out var oldRoot))
                {
                    // Rotating during a return or reflow starts at the displayed center.
                    var oldBlocks=slotBlocks[slot];
                    var oldOffset=Vector3.zero;
                    foreach(var block in oldBlocks)oldOffset+=block.Transform.localPosition;
                    scale=oldRoot.localScale;
                    position=oldRoot.localPosition+Vector3.Scale(oldOffset/oldBlocks.Count-offset,scale);
                }
                RemoveTraySlot(slot);
                var root=trayRoots.Count>0?trayRoots.Pop():new GameObject("Tray "+slot).transform;root.SetParent(transform,false);root.gameObject.SetActive(true);root.localRotation=Quaternion.identity;
                root.name="Tray "+slot;root.localPosition=position;root.localScale=scale;tray.Add(slot,root);
                trayCenters[slot]=center;
                var visuals=slotBlockLists.Count>0?slotBlockLists.Pop():new List<BlockVisual>(piece.Cells.Length);slotBlocks[slot]=visuals;trayPieces[slot]=piece;trayShapes[slot]=piece.Cells;
                foreach(var c in piece.Cells)
                {var b=Acquire(Paint(piece.Color),root);b.Transform.localPosition=new Vector3(c.X-(piece.Width-1)*.5f,0,(piece.Height-1)*.5f-c.Y);trayBlocks.Add(b);visuals.Add(b);}
                if(position!=rest||scale!=Vector3.one*TrayScale)
                    SettleTraySlot(slot,rest);
                else if(pop&&!ReducedMotion)
                    motion.Animate(root,.24f,t=>
                    {
                        float popScale=TrayScale*Mathf.Lerp(.94f,1,Motion.Cubic(t));
                        root.localScale=Vector3.one*popScale;
                        root.localPosition=center-offset*popScale;
                    },delay:slot*.06f);
            }
        }

        private void SettleTraySlot(int slot,Vector3 destination)
        {
            var root=tray[slot];
            motion.Cancel(root);
            SetTrayDragging(slot,false);
            var targetScale=Vector3.one*TrayScale;
            if(ReducedMotion||!Application.isPlaying)
            {
                root.localPosition=destination;
                root.localScale=targetScale;
                return;
            }
            var from=root.localPosition;
            var startScale=root.localScale;
            motion.Animate(root,.18f,t=>
            {
                float eased=Motion.Cubic(t);
                root.localPosition=Vector3.LerpUnclamped(from,destination,eased);
                root.localScale=Vector3.LerpUnclamped(startScale,targetScale,eased);
            });
        }

        public void SetTrayDragging(int slot,bool active)
        {
            if(!slotBlocks.TryGetValue(slot,out var visuals))return;
            if(active&&!dragMaterial)
            {
                dragMaterial=new Material(tuning.blockMaterial){name="Dragged block depth priority",renderQueue=2490};
                dragMaterial.SetFloat("_DragOverlay",1);
            }
            foreach(var block in visuals)
            {
                block.Renderer.sharedMaterial=active?dragMaterial:tuning.blockMaterial;
                block.Renderer.shadowCastingMode=active?UnityEngine.Rendering.ShadowCastingMode.Off:UnityEngine.Rendering.ShadowCastingMode.On;
                block.Renderer.receiveShadows=!active;
            }
        }
        private void RemoveTraySlot(int slot)
        {
            if(slotBlocks.TryGetValue(slot,out var visuals)){foreach(var b in visuals){trayBlocks.Remove(b);Release(b);}visuals.Clear();slotBlockLists.Push(visuals);}
            if(tray.TryGetValue(slot,out var root)){motion.Cancel(root);root.gameObject.SetActive(false);trayRoots.Push(root);tray.Remove(slot);}
            slotBlocks.Remove(slot);trayPieces.Remove(slot);trayShapes.Remove(slot);trayCenters.Remove(slot);
        }
        private Vector3 SlotCenter(int index,int count)
        {
            bool twoRows=PuzzleTray&&trayCount>=5&&count>(trayCount+1)/2;
            int columns=twoRows?(count+1)/2:Mathf.Max(1,count),row=index/columns,column=index%columns;
            int rowCount=row==0?columns:count-columns;
            if(mainCamera)
            {
                var safe=PlayfieldMetrics.SafeRect(mainCamera);float u=PlayfieldMetrics.Unit(mainCamera);
                float lane=(safe.width-100*u)/columns;
                float x=safe.center.x+(column-(rowCount-1)*.5f)*lane;
                float y=safe.yMin+(twoRows?370-row*140:300)*u;
                return PlayfieldMetrics.OnPlane(mainCamera,new Vector2(x,y),-.1f);
            }
            return new Vector3((column-(rowCount-1)*.5f)*2,-.1f,-5.2f+row);
        }
        public Vector3 TrayCenter(int slot)=>trayCenters[slot];
        public Vector3 TrayRestPosition(int slot)=>TrayCenter(slot)-TrayVisualOffset(trayPieces[slot])*TrayScale;

        private Vector3 TrayVisualOffset(Piece piece)
        {
            if(!PuzzleTray)return Vector3.zero;
            // Keep the average center of the actual tiles on its slot, even for an L or T.
            var center=Vector3.zero;
            foreach(var cell in piece.Cells)center+=new Vector3(cell.X,0,-cell.Y);
            return center/piece.Cells.Length-new Vector3((piece.Width-1)*.5f,0,-(piece.Height-1)*.5f);
        }

        public Transform Tray(int slot)=>tray.TryGetValue(slot,out var item)?item:null;
        public int HitTray(Vector2 pointer,Piece[] pieces)
        {
            int best=-1;
            float touchRadius=56*PlayfieldMetrics.Unit(mainCamera);
            float nearest=float.MaxValue;
            for(int slot=0;slot<pieces.Length;slot++)
            {
                var piece=pieces[slot];
                if(piece==null||!tray.TryGetValue(slot,out var root))continue;
                var center=root.position;
                // A returning stamp is still visible at its drag height.
                var point=PlayfieldMetrics.OnPlane(mainCamera,pointer,center.y);
                float scale=root.lossyScale.x;
                float dx=Mathf.Abs(point.x-center.x),dz=Mathf.Abs(point.z-center.z);
                var screenCenter=(Vector2)mainCamera.WorldToScreenPoint(root.TransformPoint(TrayVisualOffset(piece)));
                Vector2 screenDelta=pointer-screenCenter;
                bool minimumHit=Mathf.Abs(screenDelta.x)<touchRadius&&Mathf.Abs(screenDelta.y)<touchRadius;
                bool meshHit=dx<piece.Width*scale*.58f&&dz<piece.Height*scale*.67f;
                if(!minimumHit&&!meshHit)continue;
                float distance=screenDelta.sqrMagnitude;
                if(distance<nearest){nearest=distance;best=slot;}
            }
            return best;
        }
        public void Preview(Piece piece,Cell origin,bool valid,HashSet<Cell> lines,int slot=-1,FlipModel flip=null)
        {
            ClearPreview();if(piece==null||!valid)return;
            // Full-line filtering also protects presentation callers from passing bonded cells.
            if(valid&&lines!=null&&lines.Count>0)
            {
                for(int y=0;y<height;y++)
                {
                    bool full=true;for(int x=0;x<width;x++)if(!lines.Contains(new Cell(x,y))){full=false;break;}
                    if(full){for(int x=0;x<width;x++)previewLineCells.Add(new Cell(x,y));}
                }
                for(int x=0;x<width;x++)
                {
                    bool full=true;for(int y=0;y<height;y++)if(!lines.Contains(new Cell(x,y))){full=false;break;}
                    if(full){for(int y=0;y<height;y++)previewLineCells.Add(new Cell(x,y));}
                }
            }
            List<BlockVisual> top=null;
            if(slotBlocks.TryGetValue(slot,out top))markedSlot=slot;
            int part=0;
            foreach(var c in piece.Cells)
            {
                var cell=c+origin;
                var b=Acquire(Paint(piece.Color));
                b.Transform.localPosition=Center(cell);b.Transform.localScale=new Vector3(.98f,.08f,.98f)*pitch;
                b.Renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                b.Look(dim:0);b.ClearLinePreview(new Vector4(0,0,1,0));ghost.Add(b);
                if(previewLineCells.Contains(cell))
                {
                    AddPreviewFracture(b,cell);
                    if(top!=null)AddPreviewFracture(top[part],cell);
                }
                if(flip!=null)
                {
                    var uv=SymbolUV(flip[cell.X,cell.Y]?4:3);
                    b.Surface.Inlay(uv,tuning.predictionInk,Color.white);
                    if(top!=null)top[part].Surface.Inlay(uv,tuning.predictionInk,Color.white);
                }
                else if(plateIndex>=0)
                {
                    PaintPuzzleCell(b.Surface,cell,tuning.unfinishedInk,Color.white);
                    if(top!=null)PaintPuzzleCell(top[part].Surface,cell,tuning.unfinishedInk,Color.white);
                }
                part++;
            }
            foreach(var cell in previewLineCells)
                if(blocks.TryGetValue(cell,out var block))AddPreviewFracture(block,cell);
        }
        private void AddPreviewFracture(BlockVisual block,Cell cell)
        {
            MarkFracture(block,cell);
            previewTargets.Add(block);
        }
        private void MarkFracture(BlockVisual block,Cell cell)
        {
            block.FractureTurns=(cell.X*3+cell.Y+cell.X*cell.Y)&3;
            block.ClearLinePreview(new Vector4(block.FractureTurns+1,-1,0,tuning.predictionInk));
        }
        public void ClearPreview()
        {
            foreach(var block in previewTargets)block.ClearLinePreview(default);
            if(slotBlocks.TryGetValue(markedSlot,out var top))foreach(var block in top)block.Surface.ClearInlay();
            markedSlot=-1;
            previewTargets.Clear();previewLineCells.Clear();
            foreach(var block in ghost)Release(block);ghost.Clear();
        }
        public void Sweep(){if(!ReducedMotion)glint=-4;}
        public void GoldLook(Cell cell,bool active,float phase)
        {if(blocks.TryGetValue(cell,out var block))block.Gold(active,phase);}
        private void LateUpdate()
        {
            if(Paused)return;
            if(ReducedMotion){if(glint>-99){glint=-100;foreach(var b in blocks.Values)b.Sweep(default);}}
            if(glint>-99){glint+=Time.deltaTime*3;foreach(var b in blocks.Values)b.Sweep(new Vector4(glint,.8f,.05f,0));if(glint>5){glint=-100;foreach(var b in blocks.Values)b.Sweep(default);}}
        }
        private void OnDestroy(){motion?.Cancel(transform);if(dragMaterial){if(Application.isPlaying)Destroy(dragMaterial);else DestroyImmediate(dragMaterial);}}
    }
}
