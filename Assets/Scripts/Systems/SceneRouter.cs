using UnityEngine.SceneManagement;

namespace FlowPuzzle.Systems
{
    public static class SceneRouter
    {
        public static void LoadMainMenu()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        public static void LoadLevelSelect()
        {
            SceneManager.LoadScene(SceneNames.LevelSelect);
        }

        public static void LoadGameplay(string levelId)
        {
            GameSession.SelectedLevelId = levelId;
            SceneManager.LoadScene(SceneNames.Gameplay);
        }
    }
}
