using System;
using System.Collections.Generic;
using UnityEngine;

namespace FlowPuzzle.Core
{
    [CreateAssetMenu(menuName = "Flow Puzzle/Level Definition", fileName = "LevelDefinition")]
    public class LevelDefinition : ScriptableObject
    {
        [Serializable]
        public class NodeData
        {
            public string id = string.Empty;
            public Vector2 position;
        }

        [Serializable]
        public class EdgeData
        {
            public string fromNodeId = string.Empty;
            public string toNodeId = string.Empty;
            public int capacity = 1;
        }

        [SerializeField] private string levelId = string.Empty;
        [SerializeField] private string displayName = "Level";
        [SerializeField] private string sourceNodeId = string.Empty;
        [SerializeField] private string sinkNodeId = string.Empty;
        [SerializeField] private List<NodeData> nodes = new();
        [SerializeField] private List<EdgeData> edges = new();

        public string LevelId => levelId;
        public string DisplayName => displayName;
        public string SourceNodeId => sourceNodeId;
        public string SinkNodeId => sinkNodeId;
        public IReadOnlyList<NodeData> Nodes => nodes;
        public IReadOnlyList<EdgeData> Edges => edges;
    }
}
