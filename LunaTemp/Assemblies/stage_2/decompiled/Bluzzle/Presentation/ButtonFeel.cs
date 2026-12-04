using UnityEngine;
using UnityEngine.EventSystems;

namespace Bluzzle.Presentation
{
	public sealed class ButtonFeel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		public Motion Motion;

		public void OnPointerDown(PointerEventData e)
		{
			Scale(0.98f);
		}

		public void OnPointerUp(PointerEventData e)
		{
			Scale(1f);
		}

		public void OnPointerExit(PointerEventData e)
		{
			Scale(1f);
		}

		private void Scale(float to)
		{
			if ((bool)Motion)
			{
				Motion.Cancel(base.transform);
				Vector3 from = base.transform.localScale;
				Motion.Animate(base.transform, 0.15f, delegate(float t)
				{
					base.transform.localScale = Vector3.LerpUnclamped(from, Vector3.one * to, Motion.Cubic(t));
				});
			}
		}
	}
}
