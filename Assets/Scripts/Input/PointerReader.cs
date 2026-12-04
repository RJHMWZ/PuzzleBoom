using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !UNITY_LUNA
using UnityEngine.InputSystem;
#endif

namespace Bluzzle.Presentation
{
    public static class PointerReader
    {
        public static bool Canceled {get;private set;}
        public static Vector2 PressPosition {get;private set;}
        public static void Read(out Vector2 position,out bool down,out bool held,out bool up,out bool back)
        {
            position=Vector2.zero;down=held=up=back=Canceled=false;
#if ENABLE_INPUT_SYSTEM && !UNITY_LUNA
            if(Touchscreen.current!=null&&Touchscreen.current.primaryTouch.phase.ReadValue()==UnityEngine.InputSystem.TouchPhase.Canceled)
            {position=Touchscreen.current.primaryTouch.position.ReadValue();Canceled=true;}
            else if(Touchscreen.current!=null&&Touchscreen.current.primaryTouch.press.isPressed)
            {var touch=Touchscreen.current.primaryTouch;position=touch.position.ReadValue();PressPosition=touch.startPosition.ReadValue();down=touch.press.wasPressedThisFrame;held=touch.press.isPressed;up=touch.press.wasReleasedThisFrame;}
            else if(Touchscreen.current!=null&&Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
            {var touch=Touchscreen.current.primaryTouch;position=touch.position.ReadValue();PressPosition=touch.startPosition.ReadValue();down=touch.press.wasPressedThisFrame;up=true;}
            else if(Mouse.current!=null)
            {position=Mouse.current.position.ReadValue();PressPosition=position;down=Mouse.current.leftButton.wasPressedThisFrame;held=Mouse.current.leftButton.isPressed;up=Mouse.current.leftButton.wasReleasedThisFrame;}
            back=Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER || UNITY_LUNA
            if(UnityEngine.Input.touchCount>0)
            {var touch=UnityEngine.Input.GetTouch(0);position=touch.position;down=touch.phase==TouchPhase.Began;held=touch.phase!=TouchPhase.Ended&&touch.phase!=TouchPhase.Canceled;up=touch.phase==TouchPhase.Ended;Canceled=touch.phase==TouchPhase.Canceled;}
            else{position=UnityEngine.Input.mousePosition;down=UnityEngine.Input.GetMouseButtonDown(0);held=UnityEngine.Input.GetMouseButton(0);up=UnityEngine.Input.GetMouseButtonUp(0);}
            back=UnityEngine.Input.GetKeyDown(KeyCode.Escape);
            PressPosition=position;
#endif
        }
    }
}
