using UnityEngine;

namespace FlowPuzzle.Gameplay
{
    public class NodeView : MonoBehaviour
    {
        private SpriteRenderer? _renderer;
        private Color _baseColor;

        public string NodeId { get; private set; } = string.Empty;

        public void Initialize(string nodeId, Vector2 position, Color color)
        {
            NodeId = nodeId;
            transform.position = new Vector3(position.x, position.y, 0f);
            transform.localScale = Vector3.one * 0.55f;

            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = SpriteShapeFactory.GetCircleSprite();
            _renderer.color = color;
            _renderer.sortingOrder = 5;
            _baseColor = color;

            var collider = gameObject.AddComponent<CircleCollider2D>();
            collider.radius = 0.55f;

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(transform, false);
            labelObject.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            var label = labelObject.AddComponent<TextMesh>();
            label.text = nodeId;
            label.fontSize = 44;
            label.characterSize = 0.12f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = Color.white;
        }

        public void SetHighlighted(bool isHighlighted)
        {
            if (_renderer == null)
            {
                return;
            }

            _renderer.color = isHighlighted ? Color.Lerp(_baseColor, Color.white, 0.28f) : _baseColor;
            transform.localScale = isHighlighted ? Vector3.one * 0.66f : Vector3.one * 0.55f;
        }
    }
}
