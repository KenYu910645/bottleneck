using System.Collections.Generic;
using System.Linq;
using FlowPuzzle.Core;
using FlowPuzzle.Systems;
using FlowPuzzle.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FlowPuzzle.Gameplay
{
    public class GameplayController : MonoBehaviour
    {
        private readonly Dictionary<string, NodeView> _nodeViews = new();
        private readonly Dictionary<(string FromId, string ToId), EdgeView> _edgeViews = new();
        private readonly List<string> _currentPath = new();

        private GraphModel? _graph;
        private LevelDefinition? _level;
        private Camera? _camera;
        private Transform? _graphRoot;
        private Text? _titleText;
        private Text? _flowText;
        private Text? _pathText;
        private Text? _hintText;
        private Button? _submitButton;
        private GameObject? _winPanel;
        private Button? _nextLevelButton;

        private int _targetMaxFlow;
        private int _deliveredFlow;
        private bool _isDragging;

        private void Start()
        {
            Debug.Log("[Gameplay] Start");
            _camera = RuntimeUiFactory.EnsureCamera(new Color(0.05f, 0.07f, 0.11f, 1f), 6f);
            RuntimeUiFactory.EnsureEventSystem();
            BuildUi();
            LoadLevel();
        }

        private void Update()
        {
            if (_graph == null || _level == null || _camera == null || (_winPanel != null && _winPanel.activeSelf))
            {
                return;
            }

            if (TryGetPointerDown(out var pressPosition))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    return;
                }

                var node = GetNodeUnderPointer(pressPosition);
                if (node != null && node.NodeId == _level.SourceNodeId)
                {
                    _currentPath.Clear();
                    _currentPath.Add(node.NodeId);
                    _isDragging = true;
                    RefreshSelectionState();
                }
            }

            if (_isDragging && TryGetPressedPointerPosition(out var heldPosition))
            {
                var node = GetNodeUnderPointer(heldPosition);
                if (node != null)
                {
                    TryExtendPath(node.NodeId);
                }
            }

            if (_isDragging && TryGetPointerReleased(out _))
            {
                _isDragging = false;
                RefreshSelectionState();
            }
        }

        private void BuildUi()
        {
            Debug.Log("[Gameplay] Building HUD");
            _graphRoot = new GameObject("GraphRoot").transform;

            var canvas = RuntimeUiFactory.CreateCanvas("GameplayCanvas");

            var topPanel = RuntimeUiFactory.CreatePanel(canvas.transform, "TopPanel", new Color(0.07f, 0.1f, 0.16f, 0.88f), new Vector2(0.04f, 0.76f), new Vector2(0.96f, 0.97f), Vector2.zero, Vector2.zero);
            _titleText = RuntimeUiFactory.CreateText(topPanel, "Title", "Level", 54, TextAnchor.UpperLeft, Color.white);
            _titleText.rectTransform.anchorMin = new Vector2(0.04f, 0.56f);
            _titleText.rectTransform.anchorMax = new Vector2(0.62f, 0.94f);

            _flowText = RuntimeUiFactory.CreateText(topPanel, "FlowText", string.Empty, 34, TextAnchor.MiddleLeft, new Color(0.84f, 0.92f, 1f, 1f));
            _flowText.rectTransform.anchorMin = new Vector2(0.04f, 0.14f);
            _flowText.rectTransform.anchorMax = new Vector2(0.74f, 0.54f);

            _hintText = RuntimeUiFactory.CreateText(topPanel, "HintText", "Drag from blue to red through connected nodes.", 26, TextAnchor.LowerRight, new Color(1f, 0.82f, 0.26f, 1f));
            _hintText.rectTransform.anchorMin = new Vector2(0.55f, 0.08f);
            _hintText.rectTransform.anchorMax = new Vector2(0.96f, 0.54f);

            var bottomPanel = RuntimeUiFactory.CreatePanel(canvas.transform, "BottomPanel", new Color(0.07f, 0.1f, 0.16f, 0.88f), new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.2f), Vector2.zero, Vector2.zero);
            _pathText = RuntimeUiFactory.CreateText(bottomPanel, "PathText", "Current Path: none", 30, TextAnchor.MiddleLeft, Color.white);
            _pathText.rectTransform.anchorMin = new Vector2(0.03f, 0.18f);
            _pathText.rectTransform.anchorMax = new Vector2(0.58f, 0.82f);

            var controls = new GameObject("Controls");
            controls.transform.SetParent(bottomPanel, false);
            var controlsRect = controls.AddComponent<RectTransform>();
            controlsRect.anchorMin = new Vector2(0.58f, 0.08f);
            controlsRect.anchorMax = new Vector2(0.98f, 0.92f);
            var controlsLayout = controls.AddComponent<HorizontalLayoutGroup>();
            controlsLayout.spacing = 18f;
            controlsLayout.childAlignment = TextAnchor.MiddleRight;
            controlsLayout.childControlHeight = false;
            controlsLayout.childControlWidth = false;
            controlsLayout.childForceExpandHeight = false;
            controlsLayout.childForceExpandWidth = false;

            _submitButton = RuntimeUiFactory.CreateButton(controls.transform, "Submit Path", new Vector2(220f, 84f), new Color(0.21f, 0.57f, 0.95f, 1f), Color.white);
            _submitButton.onClick.AddListener(SubmitCurrentPath);

            var resetButton = RuntimeUiFactory.CreateButton(controls.transform, "Reset", new Vector2(180f, 84f), new Color(0.26f, 0.22f, 0.14f, 1f), Color.white);
            resetButton.onClick.AddListener(ResetLevel);

            var backButton = RuntimeUiFactory.CreateButton(controls.transform, "Levels", new Vector2(180f, 84f), new Color(0.16f, 0.22f, 0.3f, 1f), Color.white);
            backButton.onClick.AddListener(SceneRouter.LoadLevelSelect);

            _winPanel = BuildWinPanel(canvas.transform);
        }

        private GameObject BuildWinPanel(Transform parent)
        {
            var panel = RuntimeUiFactory.CreatePanel(parent, "WinPanel", new Color(0f, 0f, 0f, 0.82f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            panel.SetActive(false);

            var card = RuntimeUiFactory.CreatePanel(panel.transform, "WinCard", new Color(0.08f, 0.12f, 0.18f, 1f), new Vector2(0.13f, 0.28f), new Vector2(0.87f, 0.72f), Vector2.zero, Vector2.zero);
            var title = RuntimeUiFactory.CreateText(card, "Title", "Level Cleared", 64, TextAnchor.UpperCenter, Color.white);
            title.rectTransform.anchorMin = new Vector2(0.1f, 0.68f);
            title.rectTransform.anchorMax = new Vector2(0.9f, 0.9f);

            var body = RuntimeUiFactory.CreateText(card, "Body", "You reached the network's full max flow.", 34, TextAnchor.MiddleCenter, new Color(0.83f, 0.91f, 1f, 1f));
            body.rectTransform.anchorMin = new Vector2(0.16f, 0.42f);
            body.rectTransform.anchorMax = new Vector2(0.84f, 0.64f);

            var buttons = new GameObject("Buttons");
            buttons.transform.SetParent(card, false);
            var buttonsRect = buttons.AddComponent<RectTransform>();
            buttonsRect.anchorMin = new Vector2(0.18f, 0.12f);
            buttonsRect.anchorMax = new Vector2(0.82f, 0.3f);
            var layout = buttons.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 20f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;

            _nextLevelButton = RuntimeUiFactory.CreateButton(buttons.transform, "Next Level", new Vector2(260f, 88f), new Color(0.21f, 0.57f, 0.95f, 1f), Color.white);
            _nextLevelButton.onClick.AddListener(GoToNextLevel);

            var levelSelectButton = RuntimeUiFactory.CreateButton(buttons.transform, "Level Select", new Vector2(260f, 88f), new Color(0.16f, 0.22f, 0.3f, 1f), Color.white);
            levelSelectButton.onClick.AddListener(SceneRouter.LoadLevelSelect);

            return panel;
        }

        private void LoadLevel()
        {
            _level = LevelCatalog.GetLevel(GameSession.SelectedLevelId);
            if (_level == null)
            {
                Debug.LogError("No level definition found.");
                return;
            }

            Debug.Log($"[Gameplay] Loading level '{_level.LevelId}' ({_level.DisplayName})");
            _graph = new GraphModel(_level);
            _targetMaxFlow = MaxFlowCalculator.Calculate(_level);
            Debug.Log($"[Gameplay] Target max flow = {_targetMaxFlow}");
            _deliveredFlow = 0;
            _currentPath.Clear();
            BuildGraphVisuals();
            RefreshSelectionState();
            RefreshHud("Find a full set of paths to match the graph's max flow.");
        }

        private void BuildGraphVisuals()
        {
            if (_graphRoot == null || _level == null || _graph == null)
            {
                Debug.LogWarning("[Gameplay] BuildGraphVisuals skipped due to missing state.");
                return;
            }

            foreach (Transform child in _graphRoot)
            {
                Destroy(child.gameObject);
            }

            _nodeViews.Clear();
            _edgeViews.Clear();

            foreach (var edge in _graph.Edges)
            {
                var edgeObject = new GameObject($"Edge_{edge.FromId}_{edge.ToId}");
                edgeObject.transform.SetParent(_graphRoot, false);
                var edgeView = edgeObject.AddComponent<EdgeView>();
                var start = _graph.Nodes[edge.FromId].Position;
                var end = _graph.Nodes[edge.ToId].Position;
                edgeView.Initialize(edge.FromId, edge.ToId, start, end, edge.Capacity);
                _edgeViews[(edge.FromId, edge.ToId)] = edgeView;
            }

            foreach (var node in _graph.Nodes.Values)
            {
                var nodeObject = new GameObject($"Node_{node.Id}");
                nodeObject.transform.SetParent(_graphRoot, false);
                var nodeView = nodeObject.AddComponent<NodeView>();
                var color = node.Id == _level.SourceNodeId
                    ? new Color(0.24f, 0.64f, 1f, 1f)
                    : node.Id == _level.SinkNodeId
                        ? new Color(1f, 0.3f, 0.3f, 1f)
                        : new Color(0.83f, 0.9f, 0.98f, 1f);
                nodeView.Initialize(node.Id, node.Position, color);
                _nodeViews[node.Id] = nodeView;
            }

            Debug.Log($"[Gameplay] Spawned {_nodeViews.Count} nodes and {_edgeViews.Count} edges");
            RefreshEdgeViews();
        }

        private void TryExtendPath(string nodeId)
        {
            if (_graph == null || _currentPath.Count == 0)
            {
                return;
            }

            var lastNodeId = _currentPath[^1];
            if (nodeId == lastNodeId)
            {
                return;
            }

            if (_currentPath.Count >= 2 && nodeId == _currentPath[^2])
            {
                _currentPath.RemoveAt(_currentPath.Count - 1);
                RefreshSelectionState();
                return;
            }

            if (_currentPath.Contains(nodeId))
            {
                return;
            }

            if (_graph.TryGetEdge(lastNodeId, nodeId, out var edge) && edge != null && edge.RemainingCapacity > 0)
            {
                _currentPath.Add(nodeId);
                RefreshSelectionState();
            }
        }

        private void SubmitCurrentPath()
        {
            if (_graph == null || _level == null)
            {
                return;
            }

            var validation = PathSelectionValidator.Validate(_graph, _currentPath, _level.SourceNodeId, _level.SinkNodeId);
            if (!validation.IsValid)
            {
                Debug.Log($"[Gameplay] Submit rejected: {validation.Message}");
                RefreshHud(validation.Message);
                return;
            }

            Debug.Log($"[Gameplay] Submitting path {string.Join(" -> ", _currentPath)} with flow {validation.BottleneckFlow}");
            _graph.ApplyPath(_currentPath, validation.BottleneckFlow);
            _deliveredFlow += validation.BottleneckFlow;
            _currentPath.Clear();
            RefreshEdgeViews();
            RefreshSelectionState();

            if (_deliveredFlow >= _targetMaxFlow)
            {
                HandleWin();
            }
            else
            {
                RefreshHud($"Path submitted. Flow gained: {validation.BottleneckFlow}");
            }
        }

        private void ResetLevel()
        {
            if (_graph == null)
            {
                return;
            }

            Debug.Log("[Gameplay] Reset level");
            _graph.Reset();
            _deliveredFlow = 0;
            _currentPath.Clear();
            _isDragging = false;
            if (_winPanel != null)
            {
                _winPanel.SetActive(false);
            }

            RefreshEdgeViews();
            RefreshSelectionState();
            RefreshHud("Level reset.");
        }

        private void HandleWin()
        {
            if (_level == null)
            {
                return;
            }

            Debug.Log($"[Gameplay] Level complete: {_level.LevelId}");
            var levels = LevelCatalog.GetLevels().ToList();
            var currentIndex = levels.FindIndex(level => level.LevelId == _level.LevelId);
            ProgressService.UnlockLevel(currentIndex + 2);

            if (_nextLevelButton != null)
            {
                _nextLevelButton.gameObject.SetActive(LevelCatalog.GetNextLevel(_level.LevelId) != null);
            }

            if (_winPanel != null)
            {
                _winPanel.SetActive(true);
            }

            RefreshHud("Full max flow reached.");
        }

        private void GoToNextLevel()
        {
            if (_level == null)
            {
                return;
            }

            var nextLevel = LevelCatalog.GetNextLevel(_level.LevelId);
            if (nextLevel != null)
            {
                SceneRouter.LoadGameplay(nextLevel.LevelId);
            }
        }

        private void RefreshSelectionState()
        {
            RefreshEdgeViews();

            foreach (var pair in _nodeViews)
            {
                pair.Value.SetHighlighted(_currentPath.Contains(pair.Key));
            }

            if (_graph == null || _level == null)
            {
                return;
            }

            var validation = PathSelectionValidator.Validate(_graph, _currentPath, _level.SourceNodeId, _level.SinkNodeId);
            if (_submitButton != null)
            {
                _submitButton.interactable = validation.IsValid;
            }

            if (_pathText != null)
            {
                _pathText.text = _currentPath.Count == 0
                    ? "Current Path: none"
                    : $"Current Path: {string.Join(" -> ", _currentPath)}";
            }

            if (_currentPath.Count > 0 && _hintText != null)
            {
                _hintText.text = validation.Message;
            }
        }

        private void RefreshEdgeViews()
        {
            if (_graph == null)
            {
                return;
            }

            foreach (var edge in _graph.Edges)
            {
                var isHighlighted = false;
                for (var index = 0; index < _currentPath.Count - 1; index++)
                {
                    if (_currentPath[index] == edge.FromId && _currentPath[index + 1] == edge.ToId)
                    {
                        isHighlighted = true;
                        break;
                    }
                }

                _edgeViews[(edge.FromId, edge.ToId)].Refresh(edge.RemainingCapacity, isHighlighted);
            }
        }

        private void RefreshHud(string hint)
        {
            if (_level == null)
            {
                return;
            }

            if (_titleText != null)
            {
                _titleText.text = _level.DisplayName;
            }

            if (_flowText != null)
            {
                _flowText.text = $"Delivered Flow: {_deliveredFlow} / {_targetMaxFlow}";
            }

            if (_hintText != null)
            {
                _hintText.text = hint;
            }
        }

        private NodeView? GetNodeUnderPointer(Vector2 screenPosition)
        {
            if (_camera == null)
            {
                return null;
            }

            var worldPosition = _camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -_camera.transform.position.z));
            var hit = Physics2D.OverlapPoint(new Vector2(worldPosition.x, worldPosition.y));
            return hit != null ? hit.GetComponent<NodeView>() : null;
        }

        private static bool TryGetPointerDown(out Vector2 position)
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                position = Touchscreen.current.primaryTouch.position.ReadValue();
                return true;
            }

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                position = Mouse.current.position.ReadValue();
                return true;
            }

            position = Vector2.zero;
            return false;
        }

        private static bool TryGetPressedPointerPosition(out Vector2 position)
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                position = Touchscreen.current.primaryTouch.position.ReadValue();
                return true;
            }

            if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                position = Mouse.current.position.ReadValue();
                return true;
            }

            position = Vector2.zero;
            return false;
        }

        private static bool TryGetPointerReleased(out Vector2 position)
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
            {
                position = Touchscreen.current.primaryTouch.position.ReadValue();
                return true;
            }

            if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
            {
                position = Mouse.current.position.ReadValue();
                return true;
            }

            position = Vector2.zero;
            return false;
        }
    }
}
