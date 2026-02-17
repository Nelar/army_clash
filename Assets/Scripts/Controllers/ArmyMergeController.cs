using System.Collections.Generic;
using ArmyClash.Configs;
using ArmyClash.Core.Battle;
using ArmyClash.Core.Units;
using ArmyClash.Views;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArmyClash.Controller
{
    public sealed class ArmyMergeController
    {
        private readonly BattleConfig _battleConfig;
        private readonly UnitStatsCalculator _unitStatsCalculator;
        private readonly ArmySpawnerService _armySpawner;
        private Camera _camera;
        private List<CombatUnit> _leftUnits;
        private List<CombatUnit> _rightUnits;
        private ArmyTemplate _leftArmyTemplate;
        private ArmyTemplate _rightArmyTemplate;
        private CombatUnit _draggingUnit;
        private Plane _dragPlane;
        private float _dragY;
        private Vector3 _dragStartPosition;

        public ArmyMergeController(
            BattleConfig battleConfig,
            UnitStatsCalculator unitStatsCalculator,
            ArmySpawnerService armySpawner,
            Camera camera)
        {
            _battleConfig = battleConfig;
            _unitStatsCalculator = unitStatsCalculator;
            _armySpawner = armySpawner;
            _camera = camera;
        }

        public void SetContext(
            List<CombatUnit> leftUnits,
            List<CombatUnit> rightUnits,
            ArmyTemplate leftArmyTemplate,
            ArmyTemplate rightArmyTemplate)
        {
            _leftUnits = leftUnits;
            _rightUnits = rightUnits;
            _leftArmyTemplate = leftArmyTemplate;
            _rightArmyTemplate = rightArmyTemplate;
        }

        public void HandleInput()
        {
            if (_leftUnits == null || _rightUnits == null || _leftArmyTemplate == null || _rightArmyTemplate == null)
            {
                return;
            }

            if (!TryGetPrimaryPointerState(out var pointerState))
            {
                return;
            }

            if (_camera == null)
            {
                _camera = Camera.main;
                if (_camera == null)
                {
                    return;
                }
            }

            if (pointerState.WasPressedThisFrame)
            {
                var unit = FindUnitByScreenPoint(pointerState.ScreenPosition, _camera);
                if (unit != null)
                {
                    _draggingUnit = unit;
                    _draggingUnit.View.BeginDrag();
                    _dragStartPosition = _draggingUnit.Position;
                    _dragY = _draggingUnit.Position.y;
                    _dragPlane = new Plane(Vector3.up, new Vector3(0f, _dragY, 0f));
                }
            }

            if (_draggingUnit != null && pointerState.IsPressed)
            {
                var ray = _camera.ScreenPointToRay(pointerState.ScreenPosition);
                if (_dragPlane.Raycast(ray, out var enter))
                {
                    var hit = ray.GetPoint(enter);
                    hit.y = _dragY;
                    _draggingUnit.View.SetWorldPosition(hit);
                }
            }

            if (_draggingUnit != null && pointerState.WasReleasedThisFrame)
            {
                var source = _draggingUnit;
                _draggingUnit = null;

                var target = ResolveMergeTarget(source, pointerState.ScreenPosition, _camera);
                if (target == null || target == source || target.Side != source.Side)
                {
                    source.View.SetWorldPosition(_dragStartPosition);
                    source.View.EndDrag();
                    return;
                }

                if (!source.Archetype.CanMergeWith(target.Archetype))
                {
                    source.View.SetWorldPosition(_dragStartPosition);
                    source.View.EndDrag();
                    return;
                }

                var sourceUnits = source.Side == ArmySide.Left ? _leftUnits : _rightUnits;
                var sourceTemplate = source.Side == ArmySide.Left ? _leftArmyTemplate : _rightArmyTemplate;
                var sourceIndex = FindUnitIndexByView(source.Side, source.View);
                var targetIndex = FindUnitIndexByView(target.Side, target.View);
                if (sourceIndex < 0 || targetIndex < 0)
                {
                    source.View.SetWorldPosition(_dragStartPosition);
                    source.View.EndDrag();
                    return;
                }

                var merged = sourceTemplate.TryMerge(sourceIndex, targetIndex);
                if (!merged)
                {
                    source.View.SetWorldPosition(_dragStartPosition);
                    source.View.EndDrag();
                    return;
                }

                var removedUnit = sourceUnits[sourceIndex];
                sourceUnits.RemoveAt(sourceIndex);
                if (sourceIndex < targetIndex)
                {
                    targetIndex--;
                }

                var targetUnit = sourceUnits[targetIndex];
                var mergedArchetype = sourceTemplate.Units[targetIndex];
                var mergedStats = _unitStatsCalculator.Calculate(mergedArchetype);
                targetUnit.View.Initialize(mergedArchetype, targetUnit.Side, mergedStats.Hp);
                targetUnit.View.ConfigureForBattle(mergedStats, _battleConfig.AttackRange, 20 + (targetIndex % 40));

                var mergedCombatUnit = new CombatUnit(
                    targetUnit.Id,
                    targetUnit.Side,
                    mergedArchetype,
                    mergedStats,
                    targetUnit.View
                );
                sourceUnits[targetIndex] = mergedCombatUnit;
                source.View.EndDrag();
                _armySpawner.ReleaseView(removedUnit.View);
                mergedCombatUnit.View.PlayMergeEffect(_battleConfig.MergePulseScale, _battleConfig.MergePulseDuration);
            }
        }

        private static bool TryGetPrimaryPointerState(out PointerState state)
        {
            if (Touchscreen.current != null)
            {
                var touch = Touchscreen.current.primaryTouch;
                var isTouchActive =
                    touch.press.wasPressedThisFrame ||
                    touch.press.isPressed ||
                    touch.press.wasReleasedThisFrame;
                if (isTouchActive)
                {
                    state = new PointerState(
                        touch.position.ReadValue(),
                        touch.press.isPressed,
                        touch.press.wasPressedThisFrame,
                        touch.press.wasReleasedThisFrame
                    );
                    return true;
                }
            }

            if (Mouse.current != null)
            {
                var isMouseActive =
                    Mouse.current.leftButton.wasPressedThisFrame ||
                    Mouse.current.leftButton.isPressed ||
                    Mouse.current.leftButton.wasReleasedThisFrame;
                if (!isMouseActive)
                {
                    state = default;
                    return false;
                }

                state = new PointerState(
                    Mouse.current.position.ReadValue(),
                    Mouse.current.leftButton.isPressed,
                    Mouse.current.leftButton.wasPressedThisFrame,
                    Mouse.current.leftButton.wasReleasedThisFrame
                );
                return true;
            }

            state = default;
            return false;
        }

        private CombatUnit FindUnitByScreenPoint(
            Vector2 screenPoint,
            Camera camera)
        {
            var ray = camera.ScreenPointToRay(screenPoint);
            if (!Physics.Raycast(ray, out var hit, 1000f))
            {
                return null;
            }

            var view = hit.collider != null ? hit.collider.GetComponentInParent<UnitView>() : null;
            if (view == null)
            {
                return null;
            }

            var index = FindUnitIndexByView(ArmySide.Left, view);
            if (index >= 0 && index < _leftUnits.Count)
            {
                return _leftUnits[index];
            }

            index = FindUnitIndexByView(ArmySide.Right, view);
            if (index >= 0 && index < _rightUnits.Count)
            {
                return _rightUnits[index];
            }

            return null;
        }

        private CombatUnit ResolveMergeTarget(
            CombatUnit source,
            Vector2 pointerScreenPosition,
            Camera camera)
        {
            var pointed = FindUnitByScreenPoint(pointerScreenPosition, camera);
            if (pointed != null && pointed != source && pointed.Side == source.Side)
            {
                return pointed;
            }

            return FindNearestMergeCandidate(source, _battleConfig.MergeSnapDistance);
        }

        private CombatUnit FindNearestMergeCandidate(
            CombatUnit source,
            float maxDistance)
        {
            var candidates = source.Side == ArmySide.Left ? _leftUnits : _rightUnits;
            CombatUnit best = null;
            var bestDistance = maxDistance;
            for (var i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                if (candidate == source || !candidate.IsAlive)
                {
                    continue;
                }

                if (!source.Archetype.CanMergeWith(candidate.Archetype))
                {
                    continue;
                }

                var distance = Vector3.Distance(source.Position, candidate.Position);
                if (distance <= bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            return best;
        }

        private int FindUnitIndexByView(
            ArmySide side,
            UnitView view)
        {
            var units = side == ArmySide.Left ? _leftUnits : _rightUnits;
            for (var i = 0; i < units.Count; i++)
            {
                if (units[i].View == view)
                {
                    return i;
                }
            }

            return -1;
        }

        private readonly struct PointerState
        {
            public Vector2 ScreenPosition { get; }
            public bool IsPressed { get; }
            public bool WasPressedThisFrame { get; }
            public bool WasReleasedThisFrame { get; }

            public PointerState(Vector2 screenPosition, bool isPressed, bool wasPressedThisFrame, bool wasReleasedThisFrame)
            {
                ScreenPosition = screenPosition;
                IsPressed = isPressed;
                WasPressedThisFrame = wasPressedThisFrame;
                WasReleasedThisFrame = wasReleasedThisFrame;
            }
        }
    }
}
