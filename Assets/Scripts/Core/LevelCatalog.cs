using System.Collections.Generic;
using System.Linq;

namespace FlowPuzzle.Core
{
    public static class LevelCatalog
    {
        private static List<LevelDefinition>? _cachedLevels;

        public static IReadOnlyList<LevelDefinition> GetLevels()
        {
            _cachedLevels ??= UnityEngine.Resources.LoadAll<LevelDefinition>("Levels")
                .OrderBy(level => level.LevelId)
                .ToList();

            if (_cachedLevels.Count == 0)
            {
                UnityEngine.Debug.LogError("[LevelCatalog] No levels were found in Resources/Levels.");
            }
            else
            {
                UnityEngine.Debug.Log($"[LevelCatalog] Loaded {_cachedLevels.Count} level definitions.");
            }

            return _cachedLevels;
        }

        public static LevelDefinition? GetLevel(string? levelId)
        {
            if (string.IsNullOrWhiteSpace(levelId))
            {
                return GetLevels().FirstOrDefault();
            }

            return GetLevels().FirstOrDefault(level => level.LevelId == levelId);
        }

        public static LevelDefinition? GetNextLevel(string levelId)
        {
            var levels = GetLevels();
            for (var index = 0; index < levels.Count - 1; index++)
            {
                if (levels[index].LevelId == levelId)
                {
                    return levels[index + 1];
                }
            }

            return null;
        }
    }
}
