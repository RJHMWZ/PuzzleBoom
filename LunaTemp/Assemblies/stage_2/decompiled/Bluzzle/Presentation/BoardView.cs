using System;
using System.Collections.Generic;
using Bluzzle.Art;
using Bluzzle.Game;
using UnityEngine;
using UnityEngine.Rendering;

namespace Bluzzle.Presentation
{
	public sealed class BoardView : MonoBehaviour
	{
		private GameTuning tuning;

		private Motion motion;

		private readonly Stack<BlockVisual> pool = new Stack<BlockVisual>();

		private readonly Dictionary<Cell, BlockVisual> blocks = new Dictionary<Cell, BlockVisual>();

		private readonly Dictionary<Cell, BlockVisual> flipTurns = new Dictionary<Cell, BlockVisual>();

		private readonly List<BlockVisual> ghost = new List<BlockVisual>();

		private readonly List<GameObject> surface = new List<GameObject>();

		private readonly Stack<GameObject> surfacePool = new Stack<GameObject>();

		private readonly Dictionary<int, Transform> tray = new Dictionary<int, Transform>();

		private readonly Stack<Transform> trayRoots = new Stack<Transform>();

		private readonly List<BlockVisual> trayBlocks = new List<BlockVisual>();

		private Transform boardRoot;

		private int width;

		private int height;

		private int trayCount;

		private float pitch = 1f;

		private Vector3 offset;

		private float glint = -100f;

		private readonly List<BlockVisual> previewTargets = new List<BlockVisual>();

		private readonly HashSet<Cell> previewLineCells = new HashSet<Cell>();

		private readonly Dictionary<Cell, BlockSurface> floorTiles = new Dictionary<Cell, BlockSurface>();

		private int markedSlot = -1;

		private Vector2Int patternOrigin;

		private Vector2Int patternSize;

		private int plateIndex = -1;

		private bool mosaicRevealing;

		public const float MosaicSeatSeconds = 0.2f;

		private static readonly Cell[] AdjacentCells = new Cell[4]
		{
			new Cell(-1, 0),
			new Cell(1, 0),
			new Cell(0, -1),
			new Cell(0, 1)
		};

		private readonly Dictionary<Cell, Cell> mosaicParents = new Dictionary<Cell, Cell>();

		private Material dragMaterial;

		private readonly List<Cell> staleCells = new List<Cell>();

		private readonly Dictionary<int, Piece> trayPieces = new Dictionary<int, Piece>();

		private readonly Dictionary<int, Cell[]> trayShapes = new Dictionary<int, Cell[]>();

		private readonly Dictionary<int, Vector3> trayCenters = new Dictionary<int, Vector3>();

		private readonly Dictionary<int, List<BlockVisual>> slotBlocks = new Dictionary<int, List<BlockVisual>>();

		private readonly Stack<List<BlockVisual>> slotBlockLists = new Stack<List<BlockVisual>>();

		private float trayScale = 0.45f;

		private Camera mainCamera;

		public int PreviewLineCount => previewLineCells.Count;

		public bool Paused { get; set; }

		public bool ReducedMotion { get; set; }

		public bool PuzzleTray { get; set; }

		public Color BoardPaint { get; set; } = new Color32(220, 230, 208, byte.MaxValue);


		public float TrayScale => trayScale;

		public int PlacementPreviewCount => ghost.Count;

		public float Pitch => pitch;

		internal Vector3 BlockSize => tuning.blockMesh.bounds.size;

		public int ActiveBlocks => blocks.Count;

		public Transform BoardRoot => boardRoot;

		public Vector3 BoardCenter => offset + Vector3.up * 0.048f;

		public string LayoutKey => "Board " + width + "x" + height + (PuzzleTray ? " Puzzle" : "");

		private static Vector4 SymbolUV(int index)
		{
			Rect r = GameTuning.SymbolRegion(index);
			return new Vector4(r.center.x, r.center.y, r.width, r.height);
		}

		public void Initialize(GameTuning value, Motion animator)
		{
			tuning = value;
			motion = animator;
			mainCamera = GetComponent<BluzzleSession>()?.Camera;
			boardRoot = new GameObject("Board visuals").transform;
			boardRoot.SetParent(base.transform, false);
		}

		private GameObject MeshNode(string title, Mesh mesh, Material mat, Transform parent)
		{
			GameObject node = new GameObject(title, typeof(MeshFilter), typeof(MeshRenderer), typeof(BlockSurface));
			node.transform.SetParent(parent, false);
			node.GetComponent<MeshFilter>().sharedMesh = mesh;
			node.GetComponent<MeshRenderer>().sharedMaterial = mat;
			MeshRenderer renderer = node.GetComponent<MeshRenderer>();
			renderer.lightProbeUsage = LightProbeUsage.Off;
			renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
			return node;
		}

		private GameObject SurfaceNode(string title, Mesh mesh, bool castsShadow = false)
		{
			GameObject node = ((surfacePool.Count > 0) ? surfacePool.Pop() : MeshNode(title, mesh, tuning.blockMaterial, boardRoot));
			node.GetComponent<BlockSurface>().ClearInlay();
			node.name = title;
			node.GetComponent<MeshFilter>().sharedMesh = mesh;
			node.GetComponent<MeshRenderer>().shadowCastingMode = (castsShadow ? ShadowCastingMode.On : ShadowCastingMode.Off);
			node.transform.localRotation = Quaternion.identity;
			node.SetActive(true);
			surface.Add(node);
			return node;
		}

		public BlockVisual Acquire(Color paint, Transform parent = null)
		{
			BlockVisual item = ((pool.Count > 0) ? pool.Pop() : new BlockVisual(MeshNode("Painted block", tuning.blockMesh, tuning.blockMaterial, base.transform)));
			item.Transform.SetParent(parent ? parent : boardRoot, false);
			item.Transform.gameObject.SetActive(true);
			item.Transform.localScale = Vector3.one;
			item.Transform.localRotation = Quaternion.identity;
			item.Renderer.sharedMaterial = tuning.blockMaterial;
			item.Renderer.receiveShadows = true;
			item.Renderer.shadowCastingMode = ShadowCastingMode.On;
			item.Color = paint;
			item.Gloss = tuning.visuals.gloss;
			item.Rim = tuning.visuals.rim;
			item.ResetLook();
			return item;
		}

		public void Release(BlockVisual item)
		{
			if ((bool)item.Transform)
			{
				item.Transform.gameObject.SetActive(false);
				item.Filter.sharedMesh = tuning.blockMesh;
				item.Renderer.sharedMaterial = tuning.blockMaterial;
				item.Renderer.receiveShadows = true;
				motion.Cancel(item.Transform);
				item.Transform.SetParent(base.transform, false);
				pool.Push(item);
			}
		}

		public Color Paint(int index)
		{
			return (index < tuning.visuals.palette.Length) ? tuning.visuals.palette[Mathf.Max(0, index)] : ((Color)new Color32(131, 137, 159, byte.MaxValue));
		}

		public Vector3 Center(Cell cell)
		{
			return offset + new Vector3(((float)cell.X - (float)(width - 1) * 0.5f) * pitch, 0.048f, ((float)(height - 1) * 0.5f - (float)cell.Y) * pitch);
		}

		public Cell At(Vector3 world)
		{
			return new Cell(Mathf.RoundToInt((world.x - offset.x) / pitch + (float)(width - 1) * 0.5f), Mathf.RoundToInt((float)(height - 1) * 0.5f - (world.z - offset.z) / pitch));
		}

		public Vector3 PieceCenter(Piece piece, Cell origin)
		{
			return Center(origin) + new Vector3((float)(piece.Width - 1) * pitch * 0.5f, 0f, (float)(-(piece.Height - 1)) * pitch * 0.5f);
		}

		public Cell PieceOrigin(Piece piece, Vector3 center)
		{
			return At(center - new Vector3((float)(piece.Width - 1) * pitch * 0.5f, 0f, (float)(-(piece.Height - 1)) * pitch * 0.5f));
		}

		public void Layout(int columns, int rows, HashSet<Cell> target = null, float scale = 1f, Vector3 origin = default(Vector3), bool frame = true, float dim = 0f, int puzzleLevel = 0)
		{
			motion.Cancel(boardRoot);
			ClearBlocks();
			ClearPreview();
			ClearTray();
			floorTiles.Clear();
			glint = -100f;
			boardRoot.localPosition = Vector3.zero;
			foreach (GameObject node in surface)
			{
				node.SetActive(false);
				surfacePool.Push(node);
			}
			surface.Clear();
			width = columns;
			height = rows;
			plateIndex = ((target != null && puzzleLevel > 0) ? tuning.PlateIndex(puzzleLevel) : (-1));
			int minX = 0;
			int minY = 0;
			int maxX = width - 1;
			int maxY = height - 1;
			if (target != null && target.Count > 0)
			{
				minX = (minY = int.MaxValue);
				maxX = (maxY = int.MinValue);
				foreach (Cell c in target)
				{
					minX = Mathf.Min(minX, c.X);
					minY = Mathf.Min(minY, c.Y);
					maxX = Mathf.Max(maxX, c.X);
					maxY = Mathf.Max(maxY, c.Y);
				}
			}
			patternOrigin = new Vector2Int(minX, minY);
			patternSize = new Vector2Int(maxX - minX + 1, maxY - minY + 1);
			pitch = Mathf.Min(6.4f / (float)(maxX - minX + 1), 8f / (float)(maxY - minY + 1)) * scale;
			offset = origin;
			if ((bool)mainCamera)
			{
				Rect rect = PlayfieldMetrics.BoardRect(mainCamera);
				Vector3 low = PlayfieldMetrics.OnPlane(mainCamera, new Vector2(rect.xMin, rect.yMin));
				Vector3 high = PlayfieldMetrics.OnPlane(mainCamera, new Vector2(rect.xMax, rect.yMax));
				pitch = Mathf.Min((high.x - low.x) / ((float)(maxX - minX + 1) + 0.6f), (high.z - low.z) / ((float)(maxY - minY + 1) + 0.6f)) * scale;
				offset = (low + high) * 0.5f - new Vector3((float)(minX + maxX - width + 1) * pitch * 0.5f, 0f, (float)(height - 1 - minY - maxY) * pitch * 0.5f);
				offset.y = 0f;
			}
			if (target == null)
			{
				GameObject backing = SurfaceNode("Dark board channels", tuning.tileMesh);
				backing.transform.localPosition = offset - Vector3.up * 0.025f;
				backing.transform.localScale = new Vector3((float)width * pitch / 0.96f, 1f, (float)height * pitch / 0.96f);
				BlockSurface component = backing.GetComponent<BlockSurface>();
				Color paint = new Color32(169, 190, 154, byte.MaxValue);
				float dim2 = dim;
				component.SetLook(paint, 0f, 0f, default(Vector4), 0f, dim2);
			}
			if (target == null && frame)
			{
				GameObject border = SurfaceNode("Board frame", tuning.frameMesh, true);
				border.transform.localPosition = offset + new Vector3(0f, -0.22f, 0f);
				border.transform.localScale = new Vector3(((float)width * pitch + 0.48f) / 6.48f, 1f, ((float)height * pitch + 0.48f) / 8.48f);
				BlockSurface component2 = border.GetComponent<BlockSurface>();
				Color frame2 = tuning.visuals.frame;
				float dim2 = dim;
				component2.SetLook(frame2, 0f, 0f, default(Vector4), 0f, dim2);
			}
			for (int y = 0; y < height; y++)
			{
				for (int x = 0; x < width; x++)
				{
					Cell cell = new Cell(x, y);
					if (target == null || target.Contains(cell))
					{
						GameObject tile = SurfaceNode("Tile " + x + "," + y, tuning.tileMesh);
						tile.transform.localPosition = Center(cell) - Vector3.up * 0.043f;
						tile.transform.localScale = new Vector3(pitch, 1f, pitch);
						BlockSurface skin = tile.GetComponent<BlockSurface>();
						Color boardPaint = BoardPaint;
						float dim2 = dim;
						skin.SetLook(boardPaint, 0f, 0f, default(Vector4), 0f, dim2);
						floorTiles[cell] = skin;
						if (plateIndex >= 0)
						{
							PaintPuzzleCell(skin, cell, tuning.puzzleGuideInk, tuning.puzzleGuideTint);
						}
					}
				}
			}
			ApplySceneLayout();
		}

		private void ApplySceneLayout()
		{
			BluzzleSession session = GetComponent<BluzzleSession>();
			if ((bool)session && (bool)session.Presentation)
			{
				session.Presentation.Apply(LayoutKey, boardRoot);
			}
		}

		public void ClearBlocks()
		{
			motion.Cancel(boardRoot);
			mosaicRevealing = false;
			mosaicParents.Clear();
			ClearFloorAccents();
			FinishFlipTurns();
			foreach (BlockVisual block in blocks.Values)
			{
				Release(block);
			}
			blocks.Clear();
		}

		public void Sync(BoardModel model, float time, Placement placed = null, Vector3? dragCenter = null, bool entrance = false)
		{
			for (int y = 0; y < model.Height; y++)
			{
				for (int x = 0; x < model.Width; x++)
				{
					Cell c = new Cell(x, y);
					Tile tile = model[x, y];
					if (!tile.Occupied)
					{
						continue;
					}
					if (!blocks.TryGetValue(c, out var block))
					{
						block = Acquire(Paint(tile.Color));
						blocks.Add(c, block);
						block.Transform.localScale = Vector3.one * pitch;
						Vector3 dest = Center(c);
						block.Transform.localPosition = dest;
						if (!ReducedMotion && (entrance || (placed != null && placed.Placed.Contains(c))))
						{
							BlockVisual visual = block;
							Vector3 start = dest + Vector3.up * (pitch * (entrance ? 0.17f : 0.08f));
							visual.Transform.localPosition = start;
							float delay = (entrance ? Mathf.Min((float)x * 0.012f + (float)y * 0.004f, 0.09f) : 0f);
							motion.Animate(visual.Transform, 0.17f, delegate(float t)
							{
								visual.Transform.localPosition = Vector3.Lerp(start, dest, Motion.Cubic(t));
							}, delegate
							{
								visual.Transform.localPosition = dest;
							}, delay);
						}
					}
					block.Gold(tile.GoldUntil > time, time);
				}
			}
		}

		public List<BlockVisual> DetachCleared(Placement move)
		{
			List<BlockVisual> result = new List<BlockVisual>();
			foreach (Cell cell in move.Cleared)
			{
				if (blocks.TryGetValue(cell, out var block))
				{
					blocks.Remove(cell);
				}
				else
				{
					block = Acquire(Paint(move.Removed[cell].Color));
					block.Transform.localPosition = Center(cell);
					block.Transform.localScale = Vector3.one * pitch;
				}
				bool horizontal = move.FullRows.Contains(cell.Y);
				bool vertical = move.FullColumns.Contains(cell.X);
				int distance = 10;
				foreach (Cell landing in move.Placed)
				{
					if (horizontal && cell.Y == landing.Y)
					{
						distance = Mathf.Min(distance, Mathf.Abs(cell.X - landing.X));
					}
					if (vertical && cell.X == landing.X)
					{
						distance = Mathf.Min(distance, Mathf.Abs(cell.Y - landing.Y));
					}
				}
				block.ClearDelay = ((horizontal || vertical) ? ((float)distance * 0.01f) : 0.103f);
				MarkFracture(block, cell);
				float strength = ((move.Lines >= 2) ? tuning.rushAfterglow : (tuning.rushAfterglow * 0.72f));
				PulseFloor(cell, SurfaceAccent.AmberRing, strength, block.ClearDelay + 0.12f);
				result.Add(block);
			}
			return result;
		}

		public void Flip(FlipModel model)
		{
			FinishFlipTurns();
			ClearFloorAccents();
			for (int y = 0; y < model.Height; y++)
			{
				for (int x = 0; x < model.Width; x++)
				{
					Cell cell = new Cell(x, y);
					BlockVisual block;
					bool exists = blocks.TryGetValue(cell, out block);
					if (floorTiles.TryGetValue(cell, out var floorSkin))
					{
						floorSkin.Inlay(SymbolUV(4), 0.32f, Color.white);
					}
					if (!model[x, y])
					{
						if (exists)
						{
							blocks.Remove(cell);
							Release(block);
						}
					}
					else if (!exists)
					{
						block = Acquire(Paint(1));
						blocks.Add(cell, block);
						SetFlipRest(block, cell, true);
					}
				}
			}
		}

		public void TurnStamp(FlipModel model, Piece stamp, Cell origin)
		{
			if (ReducedMotion)
			{
				Flip(model);
				return;
			}
			for (int i = 0; i < stamp.Cells.Length; i++)
			{
				Cell cell = stamp.Cells[i] + origin;
				bool lit = model[cell.X, cell.Y];
				if (flipTurns.TryGetValue(cell, out var tile))
				{
					motion.Cancel(tile.Transform);
				}
				else if (!blocks.TryGetValue(cell, out tile))
				{
					tile = Acquire(BoardPaint);
				}
				flipTurns[cell] = tile;
				if (lit)
				{
					blocks[cell] = tile;
				}
				else
				{
					blocks.Remove(cell);
				}
				SetFlipRest(tile, cell, !lit);
				tile.Renderer.shadowCastingMode = ShadowCastingMode.Off;
				float delay = Mathf.Min(0.065f, (float)i * 0.015f);
				float life = Mathf.Max(0.18f, tuning.flipTurnSeconds);
				PulseFloor(cell, SurfaceAccent.LeafRing, 0.92f, delay + life * 0.46f);
				motion.Animate(tile.Transform, life, delegate(float t)
				{
					TurnTile(tile, cell, lit, t);
				}, delegate
				{
					flipTurns.Remove(cell);
					if (lit)
					{
						SetFlipRest(tile, cell, true);
					}
					else
					{
						Release(tile);
					}
				}, delay, true);
			}
		}

		public void BloomFlip(Cell[] stampCells, bool immediate = false)
		{
			motion.Cancel(boardRoot);
			Vector2 origin = Vector2.zero;
			for (int i = 0; i < stampCells.Length; i++)
			{
				Cell cell = stampCells[i];
				origin += new Vector2(cell.X, cell.Y);
			}
			origin /= (float)stampCells.Length;
			Color32 sunlight = new Color32(238, 238, 204, byte.MaxValue);
			Color32 sage = new Color32(210, 225, 194, byte.MaxValue);
			float reach = new Vector2(width - 1, height - 1).magnitude;
			if (immediate || ReducedMotion)
			{
				PaintBloom(1f);
			}
			else
			{
				motion.Animate(boardRoot, tuning.flipBloomSeconds, PaintBloom, null, tuning.flipTurnSeconds * 0.8f);
			}
			void PaintBloom(float time)
			{
				foreach (KeyValuePair<Cell, BlockSurface> entry in floorTiles)
				{
					Cell cell2 = entry.Key;
					BlockSurface tile = entry.Value;
					float distance = Vector2.Distance(new Vector2(cell2.X, cell2.Y), origin) / reach;
					float start = 0.48f * distance;
					float wash = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, start + 0.42f, time));
					float shade = 0.5f + 0.5f * Mathf.InverseLerp(1f, 0f, distance);
					tile.Inlay(SymbolUV(4), Mathf.Lerp(0.32f, 0.035f, wash), Color.white);
					tile.SetLook(Color.Lerp(BoardPaint, Color.Lerp(sage, sunlight, shade), wash), 0f, 0f);
				}
			}
		}

		private void TurnTile(BlockVisual tile, Cell cell, bool lit, float t)
		{
			float time = Mathf.SmoothStep(0f, 1f, t);
			bool after = t >= 0.5f;
			bool faceLit = (after ? lit : (!lit));
			float angle = (after ? (180f * (1f - time)) : (-180f * time));
			float lift = Mathf.Sin(3.14159265f * time);
			float swap = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.24f, 0.76f, t));
			float thickness = Mathf.Lerp(lit ? 0.12f : 1f, lit ? 1f : 0.12f, swap);
			float footprint = 1f - 0.15f * lift;
			Quaternion pose = Quaternion.AngleAxis(angle, Vector3.right);
			Vector3 pivot = Vector3.up * (BlockSize.y * pitch * thickness * 0.5f);
			tile.Transform.localScale = pitch * new Vector3(footprint, thickness, footprint);
			tile.Transform.localRotation = pose;
			tile.Transform.localPosition = Center(cell) + pivot + Vector3.up * (pitch * 0.29f * lift) - pose * pivot;
			PaintFlipFace(tile, faceLit);
			tile.Surface.Accent(0.13f * lift, time, SurfaceAccent.Glaze);
		}

		private void PaintFlipFace(BlockVisual tile, bool lit)
		{
			tile.Color = (lit ? Paint(1) : BoardPaint);
			tile.Look();
			tile.Surface.Inlay(SymbolUV(lit ? 3 : 4), lit ? 0.95f : 0.66f, Color.white);
		}

		private void SetFlipRest(BlockVisual tile, Cell cell, bool lit)
		{
			tile.Transform.localPosition = Center(cell);
			tile.Transform.localRotation = Quaternion.identity;
			tile.Transform.localScale = pitch * new Vector3(1f, lit ? 1f : 0.12f, 1f);
			tile.Surface.Accent(0f);
			PaintFlipFace(tile, lit);
			tile.Renderer.shadowCastingMode = ShadowCastingMode.On;
		}

		private void FinishFlipTurns()
		{
			foreach (KeyValuePair<Cell, BlockVisual> entry in flipTurns)
			{
				BlockVisual tile = entry.Value;
				motion.Cancel(tile.Transform);
				if (blocks.ContainsKey(entry.Key))
				{
					SetFlipRest(tile, entry.Key, true);
				}
				else
				{
					Release(tile);
				}
			}
			flipTurns.Clear();
		}

		private void PulseFloor(Cell cell, SurfaceAccent kind, float strength, float delay)
		{
			if (!ReducedMotion && !(strength <= 0f) && floorTiles.TryGetValue(cell, out var skin))
			{
				motion.Cancel(skin);
				skin.Accent(0f);
				motion.Animate(skin, 0.38f, delegate(float t)
				{
					float num = 1f - Mathf.SmoothStep(0.39f, 1f, t);
					skin.Accent(strength * num, t, kind);
				}, delegate
				{
					skin.Accent(0f);
				}, delay, true);
			}
		}

		private void ClearFloorAccents()
		{
			foreach (BlockSurface skin in floorTiles.Values)
			{
				motion.Cancel(skin);
				skin.Accent(0f);
			}
		}

		private void PaintPuzzleCell(BlockSurface surface, Cell cell, float amount, Color tint)
		{
			GameTuning.Plate plate = tuning.plates[plateIndex];
			Vector2 relative = new Vector2((float)(cell.X - patternOrigin.x) + 0.5f - (float)patternSize.x * 0.5f, (float)patternSize.y * 0.5f - ((float)(cell.Y - patternOrigin.y) + 0.5f));
			surface.Inlay(plate.TransferUV(plateIndex, relative, patternSize), amount, tint * plate.tint, plateIndex);
		}

		private void PaintPlate(float amount)
		{
			foreach (KeyValuePair<Cell, BlockVisual> pair in blocks)
			{
				PaintPuzzleCell(pair.Value.Surface, pair.Key, amount, Color.white);
			}
		}

		public void ShowPuzzle(PuzzleModel model, int placedSlot = -1, int liftedSlot = -1)
		{
			staleCells.Clear();
			foreach (Cell cell in blocks.Keys)
			{
				bool used = false;
				foreach (KeyValuePair<int, Cell> entry2 in model.Placed)
				{
					if (entry2.Key == liftedSlot)
					{
						continue;
					}
					Cell[] cells = model.Pieces[entry2.Key].Cells;
					foreach (Cell c2 in cells)
					{
						if (c2 + entry2.Value == cell)
						{
							used = true;
							break;
						}
					}
					if (!used)
					{
						continue;
					}
					break;
				}
				if (!used)
				{
					staleCells.Add(cell);
				}
			}
			foreach (Cell cell2 in staleCells)
			{
				Release(blocks[cell2]);
				blocks.Remove(cell2);
			}
			foreach (KeyValuePair<int, Cell> entry in model.Placed)
			{
				if (entry.Key == liftedSlot)
				{
					continue;
				}
				Cell[] cells2 = model.Pieces[entry.Key].Cells;
				foreach (Cell c in cells2)
				{
					Cell i = c + entry.Value;
					Color paint = Paint(model.Pieces[entry.Key].Color);
					if (blocks.TryGetValue(i, out var b))
					{
						if (b.Color != paint)
						{
							b.Color = paint;
							b.ResetLook();
						}
						continue;
					}
					b = Acquire(paint);
					b.Transform.localPosition = Center(i);
					b.Transform.localScale = Vector3.one * pitch;
					blocks.Add(i, b);
					if (entry.Key == placedSlot && !ReducedMotion)
					{
						SeatPuzzleTile(b);
					}
				}
			}
			if (!model.Solved)
			{
				if (plateIndex >= 0)
				{
					PaintPlate(tuning.unfinishedInk);
				}
			}
			else if (ReducedMotion || !Application.isPlaying || placedSlot < 0)
			{
				RevealMosaic(1f, null, 0);
			}
			else
			{
				StartMosaicReveal(model, placedSlot);
			}
		}

		private void SeatPuzzleTile(BlockVisual tile)
		{
			Transform pose = tile.Transform;
			Vector3 rest = pose.localPosition;
			pose.localPosition = rest + Vector3.up * (0.14f * pitch);
			motion.Animate(pose, 0.2f, delegate(float t)
			{
				float num = Mathf.Clamp01(t / 0.48f);
				pose.localPosition = rest + Vector3.up * (0.14f * pitch * (1f - num * num));
				float num2 = Mathf.Sin(3.14159265f * Mathf.InverseLerp(0.42f, 1f, t));
				pose.localScale = pitch * new Vector3(1f, 1f - 0.15f * num2, 1f);
				if (t < 0.7f)
				{
					tile.Surface.Accent(0.23f * num2, t, SurfaceAccent.Glaze);
				}
				else if (!mosaicRevealing)
				{
					tile.Surface.Accent(0f);
				}
			}, null, 0f, true);
		}

		private void StartMosaicReveal(PuzzleModel puzzle, int lastSlot)
		{
			Dictionary<Cell, int> distances = new Dictionary<Cell, int>();
			Queue<Cell> queue = new Queue<Cell>();
			mosaicParents.Clear();
			Cell[] cells = puzzle.Pieces[lastSlot].Cells;
			foreach (Cell offset in cells)
			{
				Cell cell = puzzle.Placed[lastSlot] + offset;
				distances.Add(cell, 0);
				mosaicParents.Add(cell, cell);
				queue.Enqueue(cell);
			}
			int furthest = 0;
			while (queue.Count > 0)
			{
				Cell cell2 = queue.Dequeue();
				int next = distances[cell2] + 1;
				Cell[] adjacentCells = AdjacentCells;
				foreach (Cell direction in adjacentCells)
				{
					Cell neighbor = cell2 + direction;
					if (puzzle.Target.Contains(neighbor) && !distances.ContainsKey(neighbor))
					{
						distances.Add(neighbor, next);
						mosaicParents.Add(neighbor, cell2);
						queue.Enqueue(neighbor);
						furthest = next;
					}
				}
			}
			if (plateIndex >= 0)
			{
				PaintPlate(tuning.unfinishedInk);
			}
			mosaicRevealing = true;
			motion.Cancel(boardRoot);
			motion.Animate(boardRoot, tuning.mosaicBloomSeconds, delegate(float t)
			{
				RevealMosaic(t, distances, furthest);
			}, null, 0.2f, true);
		}

		public bool TryMosaicAnchor(Vector2 plateSpot, out Cell cell, out Vector2 offsetInCell)
		{
			Vector2 relative = plateSpot - Vector2.one * 0.5f;
			relative = Vector2.Scale(relative, patternSize);
			if (plateIndex >= 0)
			{
				GameTuning.Plate plate = tuning.plates[plateIndex];
				relative = relative * plate.scale + plate.offsetInCells;
			}
			Vector2 at = new Vector2((float)patternSize.x * 0.5f + relative.x, (float)patternSize.y * 0.5f - relative.y);
			Vector2Int local = Vector2Int.FloorToInt(at);
			cell = new Cell(patternOrigin.x + local.x, patternOrigin.y + local.y);
			offsetInCell = new Vector2(at.x - (float)local.x - 0.5f, (float)local.y + 0.5f - at.y);
			return blocks.ContainsKey(cell) && Mathf.Abs(offsetInCell.x) < 0.44f && Mathf.Abs(offsetInCell.y) < 0.44f;
		}

		public Vector3 MosaicSurface(Cell cell, Vector2 offsetInCell)
		{
			BlockVisual tile;
			float height = (blocks.TryGetValue(cell, out tile) ? tile.Transform.localScale.y : Pitch);
			return Center(cell) + new Vector3(offsetInCell.x * Pitch, height * tuning.blockMesh.bounds.max.y, offsetInCell.y * Pitch);
		}

		public Cell[] MosaicRoute(Cell cell)
		{
			List<Cell> route = new List<Cell> { cell };
			Cell parent;
			while (mosaicParents.TryGetValue(cell, out parent) && parent != cell)
			{
				route.Add(parent);
				cell = parent;
			}
			if (route.Count == 1)
			{
				Cell[] adjacentCells = AdjacentCells;
				foreach (Cell direction in adjacentCells)
				{
					Cell neighbor = cell + direction;
					if (blocks.ContainsKey(neighbor))
					{
						route.Add(neighbor);
						break;
					}
				}
			}
			route.Reverse();
			return route.ToArray();
		}

		private void RevealMosaic(float t, Dictionary<Cell, int> distances, int furthest)
		{
			float window = Mathf.Clamp(tuning.revealSeconds / tuning.mosaicBloomSeconds, 0.15f, 1f);
			foreach (KeyValuePair<Cell, BlockVisual> entry in blocks)
			{
				Cell cell = entry.Key;
				int steps;
				int distance = ((distances != null && distances.TryGetValue(cell, out steps)) ? steps : furthest);
				float start = (float)distance / (float)Mathf.Max(1, furthest) * (1f - window);
				float wash = ((t >= 1f) ? 1f : Mathf.InverseLerp(start, start + window, t));
				float eased = Mathf.SmoothStep(0f, 1f, wash);
				float glow = 4f * eased * (1f - eased);
				BlockVisual tile = entry.Value;
				if (plateIndex >= 0)
				{
					PaintPuzzleCell(tile.Surface, cell, Mathf.Lerp(tuning.unfinishedInk, 1f, eased), Color.white);
				}
				tile.Transform.localPosition = Center(cell) + Vector3.up * (pitch * 0.027f * glow);
				tile.Transform.localScale = pitch * new Vector3(1f, Mathf.Lerp(1f, 0.59f, eased), 1f);
				tile.Gloss = tuning.visuals.gloss + tuning.mosaicGlaze * (0.25f * eased + 0.45f * glow);
				tile.Look();
				tile.Surface.Accent(tuning.mosaicGlaze * glow, wash, SurfaceAccent.Glaze);
			}
			if (t >= 1f)
			{
				mosaicRevealing = false;
			}
		}

		public void ClearTray()
		{
			foreach (BlockVisual b in trayBlocks)
			{
				Release(b);
			}
			trayBlocks.Clear();
			foreach (Transform t in tray.Values)
			{
				if ((bool)t)
				{
					motion.Cancel(t);
					t.gameObject.SetActive(false);
					trayRoots.Push(t);
				}
			}
			tray.Clear();
			foreach (List<BlockVisual> list in slotBlocks.Values)
			{
				list.Clear();
				slotBlockLists.Push(list);
			}
			trayPieces.Clear();
			trayShapes.Clear();
			slotBlocks.Clear();
			trayCenters.Clear();
		}

		public void ShowTray(Piece[] pieces, bool pop = true, Piece[] puzzlePieces = null, int liftedSlot = -1)
		{
			if (trayCount != pieces.Length)
			{
				ClearTray();
			}
			trayCount = pieces.Length;
			int visible = 0;
			for (int slot = 0; slot < pieces.Length; slot++)
			{
				if (pieces[slot] != null && slot != liftedSlot)
				{
					visible++;
				}
			}
			float previousScale = trayScale;
			trayScale = ((!PuzzleTray) ? 0.58f : ((trayCount >= 5) ? 0.38f : 0.55f));
			int columns = ((PuzzleTray && trayCount >= 5) ? ((trayCount + 1) / 2) : Mathf.Max(1, trayCount));
			if ((bool)mainCamera)
			{
				Rect safe = PlayfieldMetrics.SafeRect(mainCamera);
				float u = PlayfieldMetrics.Unit(mainCamera);
				Vector3 left = PlayfieldMetrics.OnPlane(mainCamera, new Vector2(safe.xMin + 44f * u, safe.yMin + 300f * u));
				float slotWidth = (PlayfieldMetrics.OnPlane(mainCamera, new Vector2(safe.xMax - 44f * u, safe.yMin + 300f * u)).x - left.x) / (float)columns;
				float halfBand = (float)((trayCount >= 5) ? 51 : 106) * u;
				Vector3 bandLow = PlayfieldMetrics.OnPlane(mainCamera, new Vector2(safe.center.x, safe.yMin + 300f * u - halfBand));
				float slotHeight = PlayfieldMetrics.OnPlane(mainCamera, new Vector2(safe.center.x, safe.yMin + 300f * u + halfBand)).z - bandLow.z;
				Piece[] array = puzzlePieces ?? pieces;
				foreach (Piece piece2 in array)
				{
					if (piece2 != null)
					{
						int width = piece2.Width;
						int height = piece2.Height;
						if (PuzzleTray)
						{
							width = (height = Mathf.Max(width, height));
						}
						trayScale = Mathf.Min(trayScale, slotWidth * 0.8f / (float)width, slotHeight / (float)height);
					}
				}
			}
			bool scaleChanged = !Mathf.Approximately(previousScale, trayScale);
			int visibleIndex = 0;
			for (int slot2 = 0; slot2 < pieces.Length; slot2++)
			{
				Piece piece = pieces[slot2];
				if (piece == null)
				{
					RemoveTraySlot(slot2);
					continue;
				}
				Vector3 center = ((slot2 == liftedSlot) ? Vector3.zero : SlotCenter(visibleIndex++, visible));
				Vector3 offset = TrayVisualOffset(piece);
				Vector3 oldCenter;
				bool moved = !trayCenters.TryGetValue(slot2, out oldCenter) || oldCenter != center;
				if (trayPieces.TryGetValue(slot2, out var previous) && previous == piece && trayShapes[slot2] == piece.Cells)
				{
					trayCenters[slot2] = center;
					if (moved || scaleChanged)
					{
						SettleTraySlot(slot2, center - offset * TrayScale);
					}
					continue;
				}
				Vector3 rest = center - offset * TrayScale;
				Vector3 position = rest;
				Vector3 scale = Vector3.one * TrayScale;
				if (PuzzleTray && !pop && !moved && tray.TryGetValue(slot2, out var oldRoot))
				{
					List<BlockVisual> oldBlocks = slotBlocks[slot2];
					Vector3 oldOffset = Vector3.zero;
					foreach (BlockVisual block in oldBlocks)
					{
						oldOffset += block.Transform.localPosition;
					}
					scale = oldRoot.localScale;
					position = oldRoot.localPosition + Vector3.Scale(oldOffset / oldBlocks.Count - offset, scale);
				}
				RemoveTraySlot(slot2);
				Transform root = ((trayRoots.Count > 0) ? trayRoots.Pop() : new GameObject("Tray " + slot2).transform);
				root.SetParent(base.transform, false);
				root.gameObject.SetActive(true);
				root.localRotation = Quaternion.identity;
				root.name = "Tray " + slot2;
				root.localPosition = position;
				root.localScale = scale;
				tray.Add(slot2, root);
				trayCenters[slot2] = center;
				List<BlockVisual> visuals = ((slotBlockLists.Count > 0) ? slotBlockLists.Pop() : new List<BlockVisual>(piece.Cells.Length));
				slotBlocks[slot2] = visuals;
				trayPieces[slot2] = piece;
				trayShapes[slot2] = piece.Cells;
				Cell[] cells = piece.Cells;
				for (int j = 0; j < cells.Length; j++)
				{
					Cell c = cells[j];
					BlockVisual b = Acquire(Paint(piece.Color), root);
					b.Transform.localPosition = new Vector3((float)c.X - (float)(piece.Width - 1) * 0.5f, 0f, (float)(piece.Height - 1) * 0.5f - (float)c.Y);
					trayBlocks.Add(b);
					visuals.Add(b);
				}
				if (position != rest || scale != Vector3.one * TrayScale)
				{
					SettleTraySlot(slot2, rest);
				}
				else if (pop && !ReducedMotion)
				{
					motion.Animate(root, 0.24f, delegate(float t)
					{
						float num = TrayScale * Mathf.Lerp(0.94f, 1f, Motion.Cubic(t));
						root.localScale = Vector3.one * num;
						root.localPosition = center - offset * num;
					}, null, (float)slot2 * 0.06f);
				}
			}
		}

		private void SettleTraySlot(int slot, Vector3 destination)
		{
			Transform root = tray[slot];
			motion.Cancel(root);
			SetTrayDragging(slot, false);
			Vector3 targetScale = Vector3.one * TrayScale;
			if (ReducedMotion || !Application.isPlaying)
			{
				root.localPosition = destination;
				root.localScale = targetScale;
				return;
			}
			Vector3 from = root.localPosition;
			Vector3 startScale = root.localScale;
			motion.Animate(root, 0.18f, delegate(float t)
			{
				float t2 = Motion.Cubic(t);
				root.localPosition = Vector3.LerpUnclamped(from, destination, t2);
				root.localScale = Vector3.LerpUnclamped(startScale, targetScale, t2);
			});
		}

		public void SetTrayDragging(int slot, bool active)
		{
			if (!slotBlocks.TryGetValue(slot, out var visuals))
			{
				return;
			}
			if (active && !dragMaterial)
			{
				dragMaterial = new Material(tuning.blockMaterial)
				{
					name = "Dragged block depth priority",
					renderQueue = 2490
				};
				dragMaterial.SetFloat("_DragOverlay", 1f);
			}
			foreach (BlockVisual block in visuals)
			{
				block.Renderer.sharedMaterial = (active ? dragMaterial : tuning.blockMaterial);
				block.Renderer.shadowCastingMode = ((!active) ? ShadowCastingMode.On : ShadowCastingMode.Off);
				block.Renderer.receiveShadows = !active;
			}
		}

		private void RemoveTraySlot(int slot)
		{
			if (slotBlocks.TryGetValue(slot, out var visuals))
			{
				foreach (BlockVisual b in visuals)
				{
					trayBlocks.Remove(b);
					Release(b);
				}
				visuals.Clear();
				slotBlockLists.Push(visuals);
			}
			if (tray.TryGetValue(slot, out var root))
			{
				motion.Cancel(root);
				root.gameObject.SetActive(false);
				trayRoots.Push(root);
				tray.Remove(slot);
			}
			slotBlocks.Remove(slot);
			trayPieces.Remove(slot);
			trayShapes.Remove(slot);
			trayCenters.Remove(slot);
		}

		private Vector3 SlotCenter(int index, int count)
		{
			bool twoRows = PuzzleTray && trayCount >= 5 && count > (trayCount + 1) / 2;
			int columns = (twoRows ? ((count + 1) / 2) : Mathf.Max(1, count));
			int row = index / columns;
			int column = index % columns;
			int rowCount = ((row == 0) ? columns : (count - columns));
			if ((bool)mainCamera)
			{
				Rect safe = PlayfieldMetrics.SafeRect(mainCamera);
				float u = PlayfieldMetrics.Unit(mainCamera);
				float lane = (safe.width - 100f * u) / (float)columns;
				float x = safe.center.x + ((float)column - (float)(rowCount - 1) * 0.5f) * lane;
				float y = safe.yMin + (float)(twoRows ? (370 - row * 140) : 300) * u;
				return PlayfieldMetrics.OnPlane(mainCamera, new Vector2(x, y), -0.1f);
			}
			return new Vector3(((float)column - (float)(rowCount - 1) * 0.5f) * 2f, -0.1f, -5.2f + (float)row);
		}

		public Vector3 TrayCenter(int slot)
		{
			return trayCenters[slot];
		}

		public Vector3 TrayRestPosition(int slot)
		{
			return TrayCenter(slot) - TrayVisualOffset(trayPieces[slot]) * TrayScale;
		}

		private Vector3 TrayVisualOffset(Piece piece)
		{
			if (!PuzzleTray)
			{
				return Vector3.zero;
			}
			Vector3 center = Vector3.zero;
			Cell[] cells = piece.Cells;
			for (int i = 0; i < cells.Length; i++)
			{
				Cell cell = cells[i];
				center += new Vector3(cell.X, 0f, -cell.Y);
			}
			return center / piece.Cells.Length - new Vector3((float)(piece.Width - 1) * 0.5f, 0f, (float)(-(piece.Height - 1)) * 0.5f);
		}

		public Transform Tray(int slot)
		{
			Transform item;
			return tray.TryGetValue(slot, out item) ? item : null;
		}

		public int HitTray(Vector2 pointer, Piece[] pieces)
		{
			int best = -1;
			float touchRadius = 56f * PlayfieldMetrics.Unit(mainCamera);
			float nearest = float.MaxValue;
			for (int slot = 0; slot < pieces.Length; slot++)
			{
				Piece piece = pieces[slot];
				if (piece == null || !tray.TryGetValue(slot, out var root))
				{
					continue;
				}
				Vector3 center = root.position;
				Vector3 point = PlayfieldMetrics.OnPlane(mainCamera, pointer, center.y);
				float scale = root.lossyScale.x;
				float dx = Mathf.Abs(point.x - center.x);
				float dz = Mathf.Abs(point.z - center.z);
				Vector2 screenCenter = mainCamera.WorldToScreenPoint(root.TransformPoint(TrayVisualOffset(piece)));
				Vector2 screenDelta = pointer - screenCenter;
				bool minimumHit = Mathf.Abs(screenDelta.x) < touchRadius && Mathf.Abs(screenDelta.y) < touchRadius;
				bool meshHit = dx < (float)piece.Width * scale * 0.58f && dz < (float)piece.Height * scale * 0.67f;
				if (minimumHit || meshHit)
				{
					float distance = screenDelta.sqrMagnitude;
					if (distance < nearest)
					{
						nearest = distance;
						best = slot;
					}
				}
			}
			return best;
		}

		public void Preview(Piece piece, Cell origin, bool valid, HashSet<Cell> lines, int slot = -1, FlipModel flip = null)
		{
			ClearPreview();
			if (piece == null || !valid)
			{
				return;
			}
			if (valid && lines != null && lines.Count > 0)
			{
				for (int y = 0; y < height; y++)
				{
					bool full2 = true;
					for (int x3 = 0; x3 < width; x3++)
					{
						if (!lines.Contains(new Cell(x3, y)))
						{
							full2 = false;
							break;
						}
					}
					if (full2)
					{
						for (int x2 = 0; x2 < width; x2++)
						{
							previewLineCells.Add(new Cell(x2, y));
						}
					}
				}
				for (int x = 0; x < width; x++)
				{
					bool full = true;
					for (int y2 = 0; y2 < height; y2++)
					{
						if (!lines.Contains(new Cell(x, y2)))
						{
							full = false;
							break;
						}
					}
					if (full)
					{
						for (int y3 = 0; y3 < height; y3++)
						{
							previewLineCells.Add(new Cell(x, y3));
						}
					}
				}
			}
			List<BlockVisual> top = null;
			if (slotBlocks.TryGetValue(slot, out top))
			{
				markedSlot = slot;
			}
			int part = 0;
			Cell[] cells = piece.Cells;
			foreach (Cell c in cells)
			{
				Cell cell = c + origin;
				BlockVisual b = Acquire(Paint(piece.Color));
				b.Transform.localPosition = Center(cell);
				b.Transform.localScale = new Vector3(0.98f, 0.08f, 0.98f) * pitch;
				b.Renderer.shadowCastingMode = ShadowCastingMode.Off;
				b.Look();
				b.ClearLinePreview(new Vector4(0f, 0f, 1f, 0f));
				ghost.Add(b);
				if (previewLineCells.Contains(cell))
				{
					AddPreviewFracture(b, cell);
					if (top != null)
					{
						AddPreviewFracture(top[part], cell);
					}
				}
				if (flip != null)
				{
					Vector4 uv = SymbolUV(flip[cell.X, cell.Y] ? 4 : 3);
					b.Surface.Inlay(uv, tuning.predictionInk, Color.white);
					top?[part].Surface.Inlay(uv, tuning.predictionInk, Color.white);
				}
				else if (plateIndex >= 0)
				{
					PaintPuzzleCell(b.Surface, cell, tuning.unfinishedInk, Color.white);
					if (top != null)
					{
						PaintPuzzleCell(top[part].Surface, cell, tuning.unfinishedInk, Color.white);
					}
				}
				part++;
			}
			foreach (Cell cell2 in previewLineCells)
			{
				if (blocks.TryGetValue(cell2, out var block))
				{
					AddPreviewFracture(block, cell2);
				}
			}
		}

		private void AddPreviewFracture(BlockVisual block, Cell cell)
		{
			MarkFracture(block, cell);
			previewTargets.Add(block);
		}

		private void MarkFracture(BlockVisual block, Cell cell)
		{
			block.FractureTurns = (cell.X * 3 + cell.Y + cell.X * cell.Y) & 3;
			block.ClearLinePreview(new Vector4(block.FractureTurns + 1, -1f, 0f, tuning.predictionInk));
		}

		public void ClearPreview()
		{
			foreach (BlockVisual block3 in previewTargets)
			{
				block3.ClearLinePreview(default(Vector4));
			}
			if (slotBlocks.TryGetValue(markedSlot, out var top))
			{
				foreach (BlockVisual block2 in top)
				{
					block2.Surface.ClearInlay();
				}
			}
			markedSlot = -1;
			previewTargets.Clear();
			previewLineCells.Clear();
			foreach (BlockVisual block in ghost)
			{
				Release(block);
			}
			ghost.Clear();
		}

		public void Sweep()
		{
			if (!ReducedMotion)
			{
				glint = -4f;
			}
		}

		public void GoldLook(Cell cell, bool active, float phase)
		{
			if (blocks.TryGetValue(cell, out var block))
			{
				block.Gold(active, phase);
			}
		}

		private void LateUpdate()
		{
			if (Paused)
			{
				return;
			}
			if (ReducedMotion && glint > -99f)
			{
				glint = -100f;
				foreach (BlockVisual b2 in blocks.Values)
				{
					b2.Sweep(default(Vector4));
				}
			}
			if (!(glint > -99f))
			{
				return;
			}
			glint += Time.deltaTime * 3f;
			foreach (BlockVisual b3 in blocks.Values)
			{
				b3.Sweep(new Vector4(glint, 0.8f, 0.05f, 0f));
			}
			if (!(glint > 5f))
			{
				return;
			}
			glint = -100f;
			foreach (BlockVisual b in blocks.Values)
			{
				b.Sweep(default(Vector4));
			}
		}

		private void OnDestroy()
		{
			motion?.Cancel(base.transform);
			if ((bool)dragMaterial)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(dragMaterial);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(dragMaterial);
				}
			}
		}
	}
}
