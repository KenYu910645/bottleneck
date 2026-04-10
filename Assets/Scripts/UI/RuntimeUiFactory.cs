using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FlowPuzzle.UI
{
    public static class RuntimeUiFactory
    {
        private static Font? _defaultFont;

        public static Camera EnsureCamera(Color backgroundColor, float orthographicSize = 5f)
        {
            var camera = Camera.main;
            if (camera == null)
            {
                Debug.Log("[RuntimeUiFactory] No main camera found. Creating one.");
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
                camera.orthographic = true;
            }
            else
            {
                Debug.Log($"[RuntimeUiFactory] Reusing camera '{camera.name}'.");
            }

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = backgroundColor;
            camera.orthographicSize = orthographicSize;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            return camera;
        }

        public static Font GetDefaultFont()
        {
            _defaultFont ??= Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return _defaultFont;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                Debug.Log("[RuntimeUiFactory] Reusing existing EventSystem.");
                return;
            }

            Debug.Log("[RuntimeUiFactory] Creating EventSystem.");
            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
        }

        public static Canvas CreateCanvas(string name)
        {
            Debug.Log($"[RuntimeUiFactory] Creating canvas '{name}'.");
            var canvasObject = new GameObject(name);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var panelObject = new GameObject(name);
            panelObject.transform.SetParent(parent, false);
            var rectTransform = panelObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = offsetMin;
            rectTransform.offsetMax = offsetMax;

            var image = panelObject.AddComponent<Image>();
            image.color = color;
            return rectTransform;
        }

        public static Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor alignment, Color color)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            var rectTransform = textObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            var text = textObject.AddComponent<Text>();
            text.font = GetDefaultFont();
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        public static Button CreateButton(Transform parent, string label, Vector2 size, Color backgroundColor, Color textColor)
        {
            var buttonObject = new GameObject($"{label}Button");
            buttonObject.transform.SetParent(parent, false);
            var rectTransform = buttonObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = size;

            var image = buttonObject.AddComponent<Image>();
            image.color = backgroundColor;

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;

            var text = CreateText(buttonObject.transform, "Label", label, 42, TextAnchor.MiddleCenter, textColor);
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 18;
            text.resizeTextMaxSize = 42;
            return button;
        }

        public static Toggle CreateToggle(Transform parent, string label, bool initialValue)
        {
            var root = new GameObject($"{label}Toggle");
            root.transform.SetParent(parent, false);
            var rootRect = root.AddComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(440f, 84f);

            var layout = root.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 20f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var toggle = root.AddComponent<Toggle>();

            var background = new GameObject("Background");
            background.transform.SetParent(root.transform, false);
            var backgroundRect = background.AddComponent<RectTransform>();
            backgroundRect.sizeDelta = new Vector2(42f, 42f);
            var backgroundImage = background.AddComponent<Image>();
            backgroundImage.color = new Color(0.16f, 0.22f, 0.3f, 1f);

            var checkmark = new GameObject("Checkmark");
            checkmark.transform.SetParent(background.transform, false);
            var checkmarkRect = checkmark.AddComponent<RectTransform>();
            checkmarkRect.anchorMin = new Vector2(0.2f, 0.2f);
            checkmarkRect.anchorMax = new Vector2(0.8f, 0.8f);
            checkmarkRect.offsetMin = Vector2.zero;
            checkmarkRect.offsetMax = Vector2.zero;
            var checkmarkImage = checkmark.AddComponent<Image>();
            checkmarkImage.color = new Color(0.45f, 0.82f, 1f, 1f);

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(root.transform, false);
            var labelText = labelObject.AddComponent<Text>();
            labelText.font = GetDefaultFont();
            labelText.fontSize = 32;
            labelText.alignment = TextAnchor.MiddleLeft;
            labelText.color = Color.white;
            labelText.text = label;
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect!.sizeDelta = new Vector2(360f, 60f);

            toggle.targetGraphic = backgroundImage;
            toggle.graphic = checkmarkImage;
            toggle.isOn = initialValue;
            return toggle;
        }
    }
}
