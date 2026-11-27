using UnityEngine;

namespace Bluzzle.Art
{
    [RequireComponent(typeof(Camera))]
    public sealed class PortraitCamera : MonoBehaviour
    {
        [SerializeField] private VisualProfile profile;
        private Camera target;
        private int width, height;
        public void Configure(VisualProfile value) { profile = value; Resize(); }
        private void OnEnable() { Resize(); }
        private void Update()
        {
            if (width != Screen.width || height != Screen.height) Resize();
        }
        private void Resize()
        {
            if (!profile) return;
            target = GetComponent<Camera>();
            width = Screen.width;
            height = Screen.height;
            target.orthographic = true;
            float aspect = Mathf.Max(.1f, target.aspect);
            target.orthographicSize = profile.referenceWidth * .5f / Mathf.Min(aspect, profile.referenceAspect);
        }
    }
}
