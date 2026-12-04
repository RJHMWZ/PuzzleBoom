using UnityEngine;

namespace Bluzzle.Presentation
{
	public static class PointerReader
	{
		public static bool Canceled { get; private set; }

		public static Vector2 PressPosition { get; private set; }

		public static void Read(out Vector2 position, out bool down, out bool held, out bool up, out bool back)
		{
			position = Vector2.zero;
			bool num = (Canceled = false);
			bool flag2 = num;
			back = num;
			down = (held = (up = flag2));
			if (Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				position = touch.position;
				down = touch.phase == TouchPhase.Began;
				held = touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled;
				up = touch.phase == TouchPhase.Ended;
				Canceled = touch.phase == TouchPhase.Canceled;
			}
			else
			{
				position = Input.mousePosition;
				down = Input.GetMouseButtonDown(0);
				held = Input.GetMouseButton(0);
				up = Input.GetMouseButtonUp(0);
			}
			back = Input.GetKeyDown(KeyCode.Escape);
			PressPosition = position;
		}
	}
}
