using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Bluzzle.Game;
using Bluzzle.Presentation;
using UnityEditor;
using UnityEngine;

namespace Bluzzle.EditorTools
{
    public static class BluzzlePreviewChecks
    {
        private static readonly BindingFlags Fields=BindingFlags.Instance|BindingFlags.NonPublic;
        private static void Check(bool ok,string message){if(!ok)throw new Exception("Line preview: "+message);}
        [MenuItem("Bluzzle/Verify completed-line previews")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play first");
            var game=UnityEngine.Object.FindObjectOfType<BluzzleSession>();game.Menu();
            var view=game.View;bool reduced=view.ReducedMotion;
            try
            {
                var one=Piece.FromRows("X",1);var row=new BoardModel(4,4);
                for(int x=0;x<3;x++)row.RestoreCell(new Cell(x,2),new Tile(0,x+1));
                row.RestoreCell(new Cell(0,1),new Tile(0,8,0,12));
                var at=new Cell(3,2);int before=row.Count;
                var lines=row.PreviewLines(one,at);var bonded=row.Preview(one,at);
                Check(lines.Count==4&&!lines.Contains(new Cell(0,1)),"row excludes bonded neighbour");
                Check(bonded.Contains(new Cell(0,1)),"actual bond resolution preserved");
                Check(row.Count==before&&!row[3,2].Occupied,"preview leaves model unchanged");
                view.BoardRoot.gameObject.SetActive(true);view.Layout(4,4);view.Sync(row,0);
                var blocks=(Dictionary<Cell,BlockVisual>)typeof(BoardView).GetField("blocks",Fields).GetValue(view);
                var data=new MaterialPropertyBlock();var neighbour=blocks[new Cell(0,1)];neighbour.Renderer.GetPropertyBlock(data);
                var originalTint=data.GetColor("_Tint");float originalEmission=data.GetFloat("_Emission");
                view.Preview(one,at,true,bonded);Check(view.PreviewLineCount==4,"defensive row-only filter");
                Check(view.BoardRoot.GetComponentsInChildren<LineRenderer>(true).Length==0,"no row or column selection frame");
                foreach(var pair in blocks)
                {
                    pair.Value.Renderer.GetPropertyBlock(data);
                    Check((data.GetVector("_ClearPreview").x>0)==(pair.Key.Y==2),"only completed row carries effect");
                    Check(data.GetFloat("_Dim")==0&&data.GetFloat("_Flash")==0,"no global dim or white wash");
                }
                neighbour.Renderer.GetPropertyBlock(data);
                Check(data.GetColor("_Tint")==originalTint&&data.GetFloat("_Emission")==originalEmission,"unrelated gold preserved");
                var rootPosition=view.BoardRoot.position;view.ReducedMotion=true;
                typeof(BoardView).GetMethod("LateUpdate",Fields).Invoke(view,null);
                blocks[new Cell(0,2)].Renderer.GetPropertyBlock(data);
                Check(data.GetVector("_ClearPreview").y==-1&&view.BoardRoot.position==rootPosition,"static accessible preview without movement");
                view.ClearPreview();Check(view.PreviewLineCount==0,"clear preview set");
                foreach(var block in blocks.Values){block.Renderer.GetPropertyBlock(data);Check(data.GetVector("_ClearPreview")==Vector4.zero,"cleared pooled state");}
                view.Preview(one,at,false,bonded);Check(view.PreviewLineCount==0,"invalid origin has no line effect");
                view.Preview(one,new Cell(2,0),true,new HashSet<Cell>());Check(view.PreviewLineCount==0,"ordinary placement has no line effect");
                var cross=new BoardModel(4,4);
                for(int x=0;x<4;x++)if(x!=2)cross.RestoreCell(new Cell(x,1),new Tile(x,x+1));
                for(int y=0;y<4;y++)if(y!=1)cross.RestoreCell(new Cell(2,y),new Tile(y,y+10));
                var union=cross.PreviewLines(one,new Cell(2,1));Check(union.Count==7,"cross union excludes duplicate intersection");
                var column=new BoardModel(4,4);for(int y=0;y<3;y++)column.RestoreCell(new Cell(1,y),new Tile(y,y+1));
                var vertical=column.PreviewLines(one,new Cell(1,3));Check(vertical.Count==4&&vertical.Contains(new Cell(1,0)),"vertical line");
                Check(column.PreviewLines(one,new Cell(1,0)).Count==0,"occupied origin rejected");
                File.WriteAllText("Documentation/Verification/line-preview-checks.txt","PASS: row, column, cross union; bonded neighbours excluded from preview while actual resolution remains; model unchanged; no unrelated dim/flash; gold preserved; invalid/no-line reset; Reduced Motion static; board stable; preview cleanup.\n");
            }
            finally{view.ClearPreview();view.ReducedMotion=reduced;game.Menu();}
        }
    }
}
