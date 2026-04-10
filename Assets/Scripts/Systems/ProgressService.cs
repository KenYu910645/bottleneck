using UnityEngine;

namespace FlowPuzzle.Systems
{
    public static class ProgressService
    {
        private const string HighestUnlockedLevelKey = "flow.highestUnlockedLevel";
        private const string MusicEnabledKey = "flow.musicEnabled";
        private const string SfxEnabledKey = "flow.sfxEnabled";

        public static int GetHighestUnlockedLevel()
        {
            return PlayerPrefs.GetInt(HighestUnlockedLevelKey, 1);
        }

        public static bool IsLevelUnlocked(int levelNumber)
        {
            return levelNumber <= GetHighestUnlockedLevel();
        }

        public static void UnlockLevel(int levelNumber)
        {
            if (levelNumber <= GetHighestUnlockedLevel())
            {
                return;
            }

            PlayerPrefs.SetInt(HighestUnlockedLevelKey, levelNumber);
            PlayerPrefs.Save();
        }

        public static bool GetMusicEnabled()
        {
            return PlayerPrefs.GetInt(MusicEnabledKey, 1) == 1;
        }

        public static void SetMusicEnabled(bool isEnabled)
        {
            PlayerPrefs.SetInt(MusicEnabledKey, isEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static bool GetSfxEnabled()
        {
            return PlayerPrefs.GetInt(SfxEnabledKey, 1) == 1;
        }

        public static void SetSfxEnabled(bool isEnabled)
        {
            PlayerPrefs.SetInt(SfxEnabledKey, isEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
