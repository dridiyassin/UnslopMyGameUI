using UnityEngine;
using UnityEngine.UI;

namespace UMGUI
{
    /// <summary>
    /// A grid that spreads its columns across its whole width: as many cells as fit with at least
    /// <see cref="minSpacing"/> between them, and the width left over shared out between the cells instead of left
    /// empty on the right. The vertical spacing stays as set. Every cell has the same width (the grid's cell size),
    /// so cards stay equal whatever their text says.
    /// </summary>
    [AddComponentMenu("Layout/Justified Grid")]
    public class JustifiedGrid : GridLayoutGroup
    {
        [Tooltip("The least room between two cells across; more when the row has width to spare.")]
        public float minSpacing = 14f;
        [Tooltip("The most room between two cells across: past this, what is left stays on the right.")]
        public float maxSpacing = 80f;

        public override void CalculateLayoutInputHorizontal()
        {
            Justify();
            base.CalculateLayoutInputHorizontal();
        }

        public override void CalculateLayoutInputVertical()
        {
            Justify();
            base.CalculateLayoutInputVertical();
        }

        public override void SetLayoutHorizontal()
        {
            Justify();
            base.SetLayoutHorizontal();
        }

        // Sets the spacing straight on the field: through the property it would ask for another layout pass.
        private void Justify()
        {
            float width = rectTransform.rect.width - padding.horizontal;
            if (width <= 0f || cellSize.x <= 0f) return;
            int columns = Mathf.Max(1, Mathf.FloorToInt((width + minSpacing + 0.001f) / (cellSize.x + minSpacing)));
            float across = columns > 1 ? Mathf.Clamp((width - columns * cellSize.x) / (columns - 1), minSpacing, maxSpacing) : minSpacing;
            m_Spacing = new Vector2(across - 0.0005f, m_Spacing.y);
        }
    }
}
