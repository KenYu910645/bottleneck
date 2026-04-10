using System.Collections.Generic;
using System.Linq;

namespace FlowPuzzle.Core
{
    public class GraphModel
    {
        public sealed class Node
        {
            public Node(string id, UnityEngine.Vector2 position)
            {
                Id = id;
                Position = position;
            }

            public string Id { get; }
            public UnityEngine.Vector2 Position { get; }
        }

        public sealed class Edge
        {
            public Edge(string fromId, string toId, int capacity)
            {
                FromId = fromId;
                ToId = toId;
                Capacity = capacity;
            }

            public string FromId { get; }
            public string ToId { get; }
            public int Capacity { get; }
            public int Flow { get; private set; }
            public int RemainingCapacity => Capacity - Flow;

            public void Reset()
            {
                Flow = 0;
            }

            public void ApplyFlow(int flow)
            {
                Flow += flow;
            }
        }

        private readonly Dictionary<string, Node> _nodes;
        private readonly Dictionary<(string FromId, string ToId), Edge> _edges;
        private readonly Dictionary<string, List<Edge>> _outgoingEdges;

        public GraphModel(LevelDefinition levelDefinition)
        {
            _nodes = levelDefinition.Nodes.ToDictionary(node => node.id, node => new Node(node.id, node.position));
            _edges = new Dictionary<(string FromId, string ToId), Edge>();
            _outgoingEdges = new Dictionary<string, List<Edge>>();

            foreach (var node in _nodes.Values)
            {
                _outgoingEdges[node.Id] = new List<Edge>();
            }

            foreach (var edgeData in levelDefinition.Edges)
            {
                var edge = new Edge(edgeData.fromNodeId, edgeData.toNodeId, edgeData.capacity);
                _edges[(edge.FromId, edge.ToId)] = edge;
                _outgoingEdges[edge.FromId].Add(edge);
            }
        }

        public IReadOnlyDictionary<string, Node> Nodes => _nodes;
        public IReadOnlyCollection<Edge> Edges => _edges.Values;

        public IEnumerable<Edge> GetOutgoingEdges(string nodeId)
        {
            return _outgoingEdges.TryGetValue(nodeId, out var edges) ? edges : Enumerable.Empty<Edge>();
        }

        public bool TryGetEdge(string fromId, string toId, out Edge? edge)
        {
            return _edges.TryGetValue((fromId, toId), out edge);
        }

        public void ApplyPath(IReadOnlyList<string> nodePath, int pathFlow)
        {
            for (var index = 0; index < nodePath.Count - 1; index++)
            {
                if (TryGetEdge(nodePath[index], nodePath[index + 1], out var edge))
                {
                    edge!.ApplyFlow(pathFlow);
                }
            }
        }

        public void Reset()
        {
            foreach (var edge in _edges.Values)
            {
                edge.Reset();
            }
        }
    }
}
