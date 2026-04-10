using System.Collections.Generic;
using System.Linq;

namespace FlowPuzzle.Core
{
    public static class MaxFlowCalculator
    {
        public static int Calculate(LevelDefinition levelDefinition)
        {
            var capacities = new Dictionary<(string FromId, string ToId), int>();
            var adjacency = new Dictionary<string, List<string>>();

            foreach (var node in levelDefinition.Nodes)
            {
                adjacency[node.id] = new List<string>();
            }

            foreach (var edge in levelDefinition.Edges)
            {
                capacities[(edge.fromNodeId, edge.toNodeId)] = edge.capacity;
                adjacency[edge.fromNodeId].Add(edge.toNodeId);

                if (!adjacency.ContainsKey(edge.toNodeId))
                {
                    adjacency[edge.toNodeId] = new List<string>();
                }

                if (!adjacency[edge.toNodeId].Contains(edge.fromNodeId))
                {
                    adjacency[edge.toNodeId].Add(edge.fromNodeId);
                }
            }

            var maxFlow = 0;

            while (TryFindAugmentingPath(levelDefinition.SourceNodeId, levelDefinition.SinkNodeId, adjacency, capacities, out var parentMap))
            {
                var pathFlow = int.MaxValue;
                var current = levelDefinition.SinkNodeId;

                while (current != levelDefinition.SourceNodeId)
                {
                    var previous = parentMap[current];
                    pathFlow = System.Math.Min(pathFlow, capacities[(previous, current)]);
                    current = previous;
                }

                current = levelDefinition.SinkNodeId;
                while (current != levelDefinition.SourceNodeId)
                {
                    var previous = parentMap[current];
                    capacities[(previous, current)] -= pathFlow;

                    var reverseKey = (current, previous);
                    capacities.TryGetValue(reverseKey, out var reverseCapacity);
                    capacities[reverseKey] = reverseCapacity + pathFlow;

                    current = previous;
                }

                maxFlow += pathFlow;
            }

            return maxFlow;
        }

        private static bool TryFindAugmentingPath(
            string sourceId,
            string sinkId,
            IReadOnlyDictionary<string, List<string>> adjacency,
            IReadOnlyDictionary<(string FromId, string ToId), int> capacities,
            out Dictionary<string, string> parentMap)
        {
            parentMap = new Dictionary<string, string>();
            var visited = new HashSet<string> { sourceId };
            var queue = new Queue<string>();
            queue.Enqueue(sourceId);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var neighbor in adjacency[current].Distinct())
                {
                    if (visited.Contains(neighbor))
                    {
                        continue;
                    }

                    capacities.TryGetValue((current, neighbor), out var residualCapacity);
                    if (residualCapacity <= 0)
                    {
                        continue;
                    }

                    visited.Add(neighbor);
                    parentMap[neighbor] = current;

                    if (neighbor == sinkId)
                    {
                        return true;
                    }

                    queue.Enqueue(neighbor);
                }
            }

            return false;
        }
    }
}
