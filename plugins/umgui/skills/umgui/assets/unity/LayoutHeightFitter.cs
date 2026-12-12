using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UMGUI
{
    /// <summary>
    /// Makes a window as tall as its layout group wants. A ContentSizeFitter would ask every layout element on the
    /// window, and a background Image wants its sprite's own height, so the window comes out as tall as the picture
    /// with empty background under the content. This asks the layout group alone. Width is left as it is.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("Layout/Layout Height Fitter")]
    public class LayoutHeightFitter : UIBehaviour, ILayoutSelfController
    {
        [Tooltip("Never shorter than this.")]
        public float minHeight;

        private LayoutGroup _group;

        private RectTransform Rect => (RectTransform)transform;

        protected override void OnEnable()
        {
            base.OnEnable();
            SetDirty();
        }

        protected override void OnDisable()
        {
            LayoutRebuilder.MarkLayoutForRebuild(Rect);
            base.OnDisable();
        }

        protected override void OnRectTransformDimensionsChange() => SetDirty();

        public void SetLayoutHorizontal() { }

        public void SetLayoutVertical()
        {
            if (_group == null) _group = GetComponent<LayoutGroup>();
            if (_group == null) return;
            float height = Mathf.Max(minHeight, _group.preferredHeight);
            if (!Mathf.Approximately(Rect.rect.height, height))
                Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }

        private void SetDirty()
        {
            if (IsActive()) LayoutRebuilder.MarkLayoutForRebuild(Rect);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            SetDirty();
        }
#endif
    }
}
