using UnityEngine;

namespace Bluzzle.Presentation
{
	public static class PlayfieldMetrics
	{
		public const float PlaneHeight = 0.048f;

		public static Rect SafeRect(Camera camera)
		{
			Rect viewport = camera.pixelRect;
			Rect safe = Screen.safeArea;
			if ((bool)camera.targetTexture || safe.width <= 0f || safe.height <= 0f)
			{
				return viewport;
			}
			float x = Mathf.Max(viewport.xMin, safe.xMin);
			float y = Mathf.Max(viewport.yMin, safe.yMin);
			float right = Mathf.Min(viewport.xMax, safe.xMax);
			float top = Mathf.Min(viewport.yMax, safe.yMax);
			return (right > x && top > y) ? Rect.MinMaxRect(x, y, right, top) : viewport;
		}

		public static float Unit(Camera camera)
		{
			Rect r = camera.pixelRect;
			return Mathf.Min(r.width / 900f, r.height / 1600f);
		}

		public static Rect BoardRect(Camera camera)
		{
			Rect safe = SafeRect(camera);
			float u = Unit(camera);
			return Rect.MinMaxRect(safe.xMin + 58f * u, safe.yMin + 460f * u, safe.xMax - 58f * u, safe.yMax - 305f * u);
		}

		public static Rect TrayReturnRect(Camera camera)
		{
			Rect viewport = camera.pixelRect;
			float u = Unit(camera);
			return Rect.MinMaxRect(viewport.xMin - 32f * u, viewport.yMin - 48f * u, viewport.xMax + 32f * u, BoardRect(camera).yMin + 42f * u);
		}

		public static bool IsTrayReturn(Camera camera, Vector2 pointer, bool canReposition)
		{
			return TrayReturnRect(camera).Contains(pointer) && (!canReposition || pointer.y < SafeRect(camera).yMin + 335f * Unit(camera));
		}

		public static Rect TrayReturnHighlight(Camera camera)
		{
			Rect safe = SafeRect(camera);
			float u = Unit(camera);
			return Rect.MinMaxRect(safe.xMin + 24f * u, safe.yMin + 164f * u, safe.xMax - 24f * u, BoardRect(camera).yMin - 10f * u);
		}

		public static Vector3 OnPlane(Camera camera, Vector2 screen, float height = 0.048f)
		{
			Ray ray = camera.ScreenPointToRay(screen);
			float denominator = ray.direction.y;
			if (Mathf.Abs(denominator) < 1E-06f)
			{
				return ray.origin;
			}
			return ray.origin + ray.direction * ((height - ray.origin.y) / denominator);
		}
	}
}
