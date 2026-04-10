using UnityEngine;

namespace FlowPuzzle.Gameplay
{
    public class EdgeView : MonoBehaviour
    {
        private LineRenderer? _lineRenderer;
        private TextMesh? _label;
        private int _capacity;

        public string FromNodeId { get; private set; } = string.Empty;
        public string ToNodeId { get; private set; } = string.Empty;

        public void Initialize(string fromNodeId, string toNodeId, Vector2 start, Vector2 end, int capacity)
        {
            FromNodeId = fromNodeId;
            ToNodeId = toNodeId;
            _capacity = capacity;

            _lineRenderer = gameObject.AddComponent<LineRenderer>();
            _lineRenderer.positionCount = 2;
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.startWidth = 0.18f;
            _lineRenderer.endWidth = 0.18f;
            _lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            _lineRenderer.sortingOrder = 1;
            _lineRenderer.SetPosition(0, new Vector3(start.x, start.y, 0f));
            _lineRenderer.SetPosition(1, new Vector3(end.x, end.y, 0f));

            var midpoint = (start + end) * 0.5f;
            var labelObject = new GameObject("CapacityLabel");
            labelObject.transform.SetParent(transform, false);
            labelObject.transform.position = new Vector3(midpoint.x, midpoint.y + 0.25f, 0f);
            _label = labelObject.AddComponent<TextMesh>();
            _label.fontSize = 40;
            _label.characterSize = 0.11f;
            _label.anchor = TextAnchor.MiddleCenter;
            _label.alignment = TextAlignment.Center;

            Refresh(capacity, false);
        }

        public void Refresh(int remainingCapacity, bool isHighlighted)
        {
            if (_lineRenderer == null || _label == null)
            {
                return;
            }

            var baseColor = remainingCapacity > 0 ? new Color(0.82f, 0.88f, 0.95f, 1f) : new Color(0.35f, 0.39f, 0.44f, 1f);
            var highlightColor = new Color(1f, 0.82f, 0.26f, 1f);
            var finalColor = isHighlighted ? highlightColor : baseColor;

            _lineRenderer.startColor = finalColor;
            _lineRenderer.endColor = finalColor;
            _lineRenderer.startWidth = isHighlighted ? 0.24f : 0.18f;
            _lineRenderer.endWidth = isHighlighted ? 0.24f : 0.18f;

            _label.text = $"{remainingCapacity}/{_capacity}";
            _label.color = finalColor;
        }
    }
}
