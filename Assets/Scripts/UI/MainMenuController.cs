using FlowPuzzle.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace FlowPuzzle.UI
{
    public class MainMenuController : MonoBehaviour
    {
        private GameObject? _settingsPanel;
        private GameObject? _creditsPanel;

        private void Start()
        {
            Debug.Log("[MainMenu] Start");
            RuntimeUiFactory.EnsureCamera(new Color(0.07f, 0.11f, 0.18f, 1f), 5f);
            RuntimeUiFactory.EnsureEventSystem();
            BuildUi();
        }

        private void BuildUi()
        {
            Debug.Log("[MainMenu] Building UI");
            var canvas = RuntimeUiFactory.CreateCanvas("MainMenuCanvas");
            var rootPanel = RuntimeUiFactory.CreatePanel(canvas.transform, "Root", new Color(0.09f, 0.13f, 0.2f, 0.92f), Vector2.zero, Vector2.one, new Vector2(40f, 40f), new Vector2(-40f, -40f));

            var title = RuntimeUiFactory.CreateText(rootPanel, "Title", "Flow Puzzle", 96, TextAnchor.UpperCenter, Color.white);
            title.rectTransform.anchorMin = new Vector2(0.1f, 0.76f);
            title.rectTransform.anchorMax = new Vector2(0.9f, 0.92f);

            var subtitle = RuntimeUiFactory.CreateText(rootPanel, "Subtitle", "Route flow through the network and clear every bottleneck.", 34, TextAnchor.UpperCenter, new Color(0.8f, 0.89f, 0.98f, 1f));
            subtitle.rectTransform.anchorMin = new Vector2(0.12f, 0.68f);
            subtitle.rectTransform.anchorMax = new Vector2(0.88f, 0.78f);

            var menuColumn = new GameObject("MenuColumn");
            menuColumn.transform.SetParent(rootPanel, false);
            var menuRect = menuColumn.AddComponent<RectTransform>();
            menuRect.anchorMin = new Vector2(0.2f, 0.18f);
            menuRect.anchorMax = new Vector2(0.8f, 0.6f);
            menuRect.offsetMin = Vector2.zero;
            menuRect.offsetMax = Vector2.zero;

            var layout = menuColumn.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 28f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlHeight = false;
            layout.childControlWidth = false;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;

            var playButton = RuntimeUiFactory.CreateButton(menuColumn.transform, "Play", new Vector2(420f, 110f), new Color(0.21f, 0.57f, 0.95f, 1f), Color.white);
            playButton.onClick.AddListener(SceneRouter.LoadLevelSelect);

            var settingsButton = RuntimeUiFactory.CreateButton(menuColumn.transform, "Settings", new Vector2(420f, 110f), new Color(0.16f, 0.22f, 0.3f, 1f), Color.white);
            settingsButton.onClick.AddListener(() => SetPanelState(_settingsPanel, true));

            var creditsButton = RuntimeUiFactory.CreateButton(menuColumn.transform, "Credits", new Vector2(420f, 110f), new Color(0.16f, 0.22f, 0.3f, 1f), Color.white);
            creditsButton.onClick.AddListener(() => SetPanelState(_creditsPanel, true));

            var quitButton = RuntimeUiFactory.CreateButton(menuColumn.transform, "Quit", new Vector2(420f, 110f), new Color(0.3f, 0.16f, 0.18f, 1f), Color.white);
            quitButton.onClick.AddListener(() =>
            {
                Debug.Log("Quit requested.");
                Application.Quit();
            });

            _settingsPanel = BuildSettingsPanel(canvas.transform);
            _creditsPanel = BuildCreditsPanel(canvas.transform);
            Debug.Log("[MainMenu] UI ready");
        }

        private GameObject BuildSettingsPanel(Transform parent)
        {
            Debug.Log("[MainMenu] Building Settings panel");
            var panel = RuntimeUiFactory.CreatePanel(parent, "SettingsPanel", new Color(0f, 0f, 0f, 0.78f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            panel.SetActive(false);

            var card = RuntimeUiFactory.CreatePanel(panel.transform, "Card", new Color(0.1f, 0.14f, 0.22f, 1f), new Vector2(0.13f, 0.22f), new Vector2(0.87f, 0.78f), Vector2.zero, Vector2.zero);
            var title = RuntimeUiFactory.CreateText(card, "Title", "Settings", 60, TextAnchor.UpperCenter, Color.white);
            title.rectTransform.anchorMin = new Vector2(0.1f, 0.78f);
            title.rectTransform.anchorMax = new Vector2(0.9f, 0.94f);

            var content = new GameObject("Content");
            content.transform.SetParent(card, false);
            var contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.15f, 0.3f);
            contentRect.anchorMax = new Vector2(0.85f, 0.7f);
            var contentLayout = content.AddComponent<VerticalLayoutGroup>();
            contentLayout.spacing = 30f;
            contentLayout.childAlignment = TextAnchor.MiddleCenter;
            contentLayout.childControlWidth = false;
            contentLayout.childControlHeight = false;
            contentLayout.childForceExpandWidth = false;
            contentLayout.childForceExpandHeight = false;

            var musicToggle = RuntimeUiFactory.CreateToggle(content.transform, "Music", ProgressService.GetMusicEnabled());
            musicToggle.onValueChanged.AddListener(ProgressService.SetMusicEnabled);

            var sfxToggle = RuntimeUiFactory.CreateToggle(content.transform, "SFX", ProgressService.GetSfxEnabled());
            sfxToggle.onValueChanged.AddListener(ProgressService.SetSfxEnabled);

            var closeButton = RuntimeUiFactory.CreateButton(card, "Back", new Vector2(320f, 90f), new Color(0.21f, 0.57f, 0.95f, 1f), Color.white);
            closeButton.GetComponent<RectTransform>()!.anchorMin = new Vector2(0.5f, 0.08f);
            closeButton.GetComponent<RectTransform>()!.anchorMax = new Vector2(0.5f, 0.08f);
            closeButton.onClick.AddListener(() => SetPanelState(panel, false));
            return panel;
        }

        private GameObject BuildCreditsPanel(Transform parent)
        {
            Debug.Log("[MainMenu] Building Credits panel");
            var panel = RuntimeUiFactory.CreatePanel(parent, "CreditsPanel", new Color(0f, 0f, 0f, 0.78f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            panel.SetActive(false);

            var card = RuntimeUiFactory.CreatePanel(panel.transform, "Card", new Color(0.1f, 0.14f, 0.22f, 1f), new Vector2(0.13f, 0.22f), new Vector2(0.87f, 0.78f), Vector2.zero, Vector2.zero);
            var title = RuntimeUiFactory.CreateText(card, "Title", "Credits", 60, TextAnchor.UpperCenter, Color.white);
            title.rectTransform.anchorMin = new Vector2(0.1f, 0.78f);
            title.rectTransform.anchorMax = new Vector2(0.9f, 0.94f);

            var body = RuntimeUiFactory.CreateText(card, "Body", "Prototype by you and Codex.\nBuilt as a code-driven Unity flow puzzle slice.", 34, TextAnchor.MiddleCenter, new Color(0.86f, 0.92f, 1f, 1f));
            body.rectTransform.anchorMin = new Vector2(0.15f, 0.3f);
            body.rectTransform.anchorMax = new Vector2(0.85f, 0.68f);

            var closeButton = RuntimeUiFactory.CreateButton(card, "Back", new Vector2(320f, 90f), new Color(0.21f, 0.57f, 0.95f, 1f), Color.white);
            closeButton.GetComponent<RectTransform>()!.anchorMin = new Vector2(0.5f, 0.08f);
            closeButton.GetComponent<RectTransform>()!.anchorMax = new Vector2(0.5f, 0.08f);
            closeButton.onClick.AddListener(() => SetPanelState(panel, false));
            return panel;
        }

        private static void SetPanelState(GameObject? panel, bool isVisible)
        {
            if (panel != null)
            {
                panel.SetActive(isVisible);
            }
        }
    }
}
