using UnityEngine;

namespace Bluzzle.Presentation
{
    /// <summary>Shared screen geometry for the board, tray, and drag plane.</summary>
    public static class PlayfieldMetrics
    {
        public const float PlaneHeight=.048f;
#if UNITY_EDITOR
        public static Rect? SafeAreaOverride;
#endif
        public static Rect SafeRect(Camera camera)
        {
            var viewport=camera.pixelRect;var safe=Screen.safeArea;
#if UNITY_EDITOR
            if(SafeAreaOverride.HasValue)safe=SafeAreaOverride.Value;
#endif
            if(camera.targetTexture||safe.width<=0||safe.height<=0)return viewport;
            float x=Mathf.Max(viewport.xMin,safe.xMin),y=Mathf.Max(viewport.yMin,safe.yMin);
            float right=Mathf.Min(viewport.xMax,safe.xMax),top=Mathf.Min(viewport.yMax,safe.yMax);
            return right>x&&top>y?Rect.MinMaxRect(x,y,right,top):viewport;
        }
        public static float Unit(Camera camera){var r=camera.pixelRect;return Mathf.Min(r.width/900f,r.height/1600f);}
        public static Rect BoardRect(Camera camera)
        {
            var safe=SafeRect(camera);float u=Unit(camera);
            return Rect.MinMaxRect(safe.xMin+58*u,safe.yMin+460*u,safe.xMax-58*u,safe.yMax-305*u);
        }
        public static Rect TrayReturnRect(Camera camera)
        {
            var viewport=camera.pixelRect;
            float u=Unit(camera);
            return Rect.MinMaxRect(viewport.xMin-32*u,viewport.yMin-48*u,viewport.xMax+32*u,BoardRect(camera).yMin+42*u);
        }
        public static bool IsTrayReturn(Camera camera,Vector2 pointer,bool canReposition)
        {
            // The lower tray always accepts a return. Where it meets the board, respect a valid reposition.
            return TrayReturnRect(camera).Contains(pointer)&&(!canReposition||pointer.y<SafeRect(camera).yMin+335*Unit(camera));
        }
        public static Rect TrayReturnHighlight(Camera camera)
        {
            var safe=SafeRect(camera);
            float u=Unit(camera);
            return Rect.MinMaxRect(safe.xMin+24*u,safe.yMin+164*u,safe.xMax-24*u,BoardRect(camera).yMin-10*u);
        }
        public static Vector3 OnPlane(Camera camera,Vector2 screen,float height=PlaneHeight)
        {
            var ray=camera.ScreenPointToRay(screen);
            // Extend the projection line beyond the near plane as well. A far off-screen
            // point can intersect behind the ray origin; returning world zero there
            // incorrectly turns an invalid release into a placement at board centre.
            float denominator=ray.direction.y;
            if(Mathf.Abs(denominator)<.000001f)return ray.origin;
            return ray.origin+ray.direction*((height-ray.origin.y)/denominator);
        }
    }
}
