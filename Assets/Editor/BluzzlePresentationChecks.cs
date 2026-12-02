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
    public static class BluzzlePresentationChecks
    {
        private const BindingFlags Fields=BindingFlags.Instance|BindingFlags.NonPublic;
        private static void Check(bool ok,string message){if(!ok)throw new Exception("Presentation: "+message);}
        [MenuItem("Bluzzle/Verify incremental presentation")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play mode first");
            var game=UnityEngine.Object.FindObjectOfType<BluzzleSession>();game.Menu();
            var view=game.View;
            try
            {
                var blocks=(Dictionary<Cell,BlockVisual>)typeof(BoardView).GetField("blocks",Fields).GetValue(view);
                view.Layout(4,4);
                var a=Piece.FromRows("XX",0);var b=Piece.FromRows("X/X",2);
                view.ShowTray(new[]{a,b},false);var root=view.Tray(1);var child=root.GetChild(0);
                view.ShowTray(new Piece[]{null,b},false);
                Check(view.Tray(0)==null&&view.Tray(1)==root&&root.GetChild(0)==child,"unchanged tray retains root and blocks");
                b.Rotate();view.ShowTray(new Piece[]{null,b},false);
                Check(Mathf.Abs(view.Tray(1).GetChild(1).localPosition.x-view.Tray(1).GetChild(0).localPosition.x)>.9f,"rotated tray shape updates");
                var puzzle=new PuzzleModel(new[]{new Cell(0,0),new Cell(1,0)},new[]{Piece.FromRows("X",0),Piece.FromRows("X",2)});
                puzzle.Place(0,new Cell(0,0));view.ShowPuzzle(puzzle);var retained=blocks[new Cell(0,0)];
                puzzle.Place(1,new Cell(1,0));view.ShowPuzzle(puzzle);
                Check(ReferenceEquals(retained,blocks[new Cell(0,0)]),"placing Puzzle piece preserves existing cell");
                puzzle.Undo();view.ShowPuzzle(puzzle);
                Check(blocks.Count==1&&ReferenceEquals(retained,blocks[new Cell(0,0)]),"Puzzle Undo removes only changed cell");
                view.Layout(4,4);var board=new BoardModel(4,4);
                board.RestoreCell(new Cell(0,0),new Tile(0,1,0,10));view.Sync(board,1);
                var gold=blocks[new Cell(0,0)];var data=new MaterialPropertyBlock();
                gold.Renderer.GetPropertyBlock(data);Color tint=data.GetColor("_Tint");float emission=data.GetFloat("_Emission");
                view.Preview(Piece.FromRows("X",2),new Cell(1,1),true,new HashSet<Cell>{new Cell(3,3)});
                view.GoldLook(new Cell(0,0),true,1);view.Sweep();
                typeof(BoardView).GetMethod("LateUpdate",Fields).Invoke(view,null);
                gold.Renderer.GetPropertyBlock(data);
                Check(data.GetColor("_Tint")==tint&&Mathf.Approximately(data.GetFloat("_Emission"),emission),"preview and sweep preserve gold paint/emission");
                Check(data.GetFloat("_Dim")==0&&data.GetFloat("_Flash")==0&&data.GetVector("_Glint").z>0,"unrelated gold keeps original appearance and sweep");
                view.ClearPreview();gold.Renderer.GetPropertyBlock(data);
                Check(data.GetFloat("_Dim")==0&&data.GetFloat("_Emission")>0&&data.GetVector("_Glint").z>0,"clearing preview preserves other effects");
                view.Paused=true;float sweep=(float)typeof(BoardView).GetField("glint",Fields).GetValue(view);
                typeof(BoardView).GetMethod("LateUpdate",Fields).Invoke(view,null);
                Check((float)typeof(BoardView).GetField("glint",Fields).GetValue(view)==sweep,"paused sweep does not advance");
                view.Paused=false;view.ReducedMotion=true;
                typeof(BoardView).GetMethod("LateUpdate",Fields).Invoke(view,null);gold.Renderer.GetPropertyBlock(data);
                Check(data.GetVector("_Glint").z==0&&data.GetFloat("_Emission")>0,"reduced motion removes sweep while keeping gold");
                view.GoldLook(new Cell(0,0),false,11);gold.Renderer.GetPropertyBlock(data);
                Check(data.GetFloat("_Emission")==0&&data.GetColor("_Tint")==gold.Color,"expired gold restores base paint");
                File.WriteAllText("Documentation/Verification/presentation-checks.txt","PASS in Unity Play: unchanged tray/Puzzle visuals retained, rotated tray updated, Undo reconciled, unrelated gold unchanged by preview and sweep, pause freezes sweep, reduced motion clears sweep, expired gold restores base paint.\n");
            }
            finally{view.Paused=false;view.ReducedMotion=game.ReducedMotion;game.Menu();}
        }
    }
}
