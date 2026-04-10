using FlowPuzzle.Core;
using FlowPuzzle.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace FlowPuzzle.UI
{
    public class LevelSelectController : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("[LevelSelect] Start");
            RuntimeUiFactory.EnsureCamera(new Color(0.08f, 0.11f, 0.18f, 1f), 5f);
            RuntimeUiFactory.EnsureEventSystem();
            BuildUi();
        }

        private void BuildUi()
        {
            Debug.Log($"[LevelSelect] Building UI with {LevelCatalog.GetLevels().Count} levels");
            var canvas = RuntimeUiFactory.CreateCanvas("LevelSelectCanvas");
            var root = RuntimeUiFactory.CreatePanel(canvas.transform, "Root", new Color(0.09f, 0.13f, 0.2f, 0.94f), Vector2.zero, Vector2.one, new Vector2(40f, 40f), new Vector2(-40f, -40f));

            var title = RuntimeUiFactory.CreateText(root, "Title", "Choose A Level", 76, TextAnchor.UpperCenter, Color.white);
            title.rectTransform.anchorMin = new Vector2(0.1f, 0.84f);
            title.rectTransform.anchorMax = new Vector2(0.9f, 0.95f);

            var subtitle = RuntimeUiFactory.CreateText(root, "Subtitle", "Clear each network by reaching the graph's full max flow.", 30, TextAnchor.UpperCenter, new Color(0.82f, 0.9f, 0.98f, 1f));
            subtitle.rectTransform.anchorMin = new Vector2(0.14f, 0.76f);
            subtitle.rectTransform.anchorMax = new Vector2(0.86f, 0.84f);

            var list = new GameObject("LevelList");
            list.transform.SetParent(root, false);
            var listRect = list.AddComponent<RectTransform>();
            listRect.anchorMin = new Vector2(0.18f, 0.22f);
            listRect.anchorMax = new Vector2(0.82f, 0.68f);
            var layout = list.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 28f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlHeight = false;
            layout.childControlWidth = false;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;

            var levels = LevelCatalog.GetLevels();
            for (var index = 0; index < levels.Count; index++)
            {
                var level = levels[index];
                var levelNumber = index + 1;
                var unlocked = ProgressService.IsLevelUnlocked(levelNumber);
                Debug.Log($"[LevelSelect] Level button {level.DisplayName} unlocked={unlocked}");
                var label = unlocked ? level.DisplayName : $"{level.DisplayName}  (Locked)";
                var button = RuntimeUiFactory.CreateButton(list.transform, label, new Vector2(520f, 110f), unlocked ? new Color(0.21f, 0.57f, 0.95f, 1f) : new Color(0.18f, 0.22f, 0.26f, 1f), Color.white);
                button.interactable = unlocked;
                if (unlocked)
                {
                    var selectedLevelId = level.LevelId;
                    button.onClick.AddListener(() => SceneRouter.LoadGameplay(selectedLevelId));
                }
            }

            var backButton = RuntimeUiFactory.CreateButton(root, "Back", new Vector2(300f, 90f), new Color(0.16f, 0.22f, 0.3f, 1f), Color.white);
            backButton.GetComponent<RectTransform>()!.anchorMin = new Vector2(0.5f, 0.09f);
            backButton.GetComponent<RectTransform>()!.anchorMax = new Vector2(0.5f, 0.09f);
            backButton.onClick.AddListener(SceneRouter.LoadMainMenu);
        }
    }
}
