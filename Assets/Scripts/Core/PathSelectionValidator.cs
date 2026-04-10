using System.Collections.Generic;

namespace FlowPuzzle.Core
{
    public readonly struct PathValidationResult
    {
        public PathValidationResult(bool isValid, int bottleneckFlow, string message)
        {
            IsValid = isValid;
            BottleneckFlow = bottleneckFlow;
            Message = message;
        }

        public bool IsValid { get; }
        public int BottleneckFlow { get; }
        public string Message { get; }
    }

    public static class PathSelectionValidator
    {
        public static PathValidationResult Validate(GraphModel graph, IReadOnlyList<string> nodePath, string sourceId, string sinkId)
        {
            if (nodePath.Count < 2)
            {
                return new PathValidationResult(false, 0, "Drag through connected nodes to build a path.");
            }

            if (nodePath[0] != sourceId)
            {
                return new PathValidationResult(false, 0, "The path must start at the blue source node.");
            }

            if (nodePath[^1] != sinkId)
            {
                return new PathValidationResult(false, 0, "The path must end at the red sink node.");
            }

            var visited = new HashSet<string>();
            var bottleneck = int.MaxValue;

            for (var index = 0; index < nodePath.Count; index++)
            {
                if (!visited.Add(nodePath[index]))
                {
                    return new PathValidationResult(false, 0, "Looping paths are not allowed.");
                }

                if (index == nodePath.Count - 1)
                {
                    continue;
                }

                if (!graph.TryGetEdge(nodePath[index], nodePath[index + 1], out var edge) || edge == null)
                {
                    return new PathValidationResult(false, 0, "Each step must follow an available edge.");
                }

                if (edge.RemainingCapacity <= 0)
                {
                    return new PathValidationResult(false, 0, "That edge is already exhausted.");
                }

                bottleneck = System.Math.Min(bottleneck, edge.RemainingCapacity);
            }

            return new PathValidationResult(true, bottleneck, $"Valid path. Flow gained: {bottleneck}");
        }
    }
}
