using System.Collections.Generic;
using ArmyClash.Core.Battle;
using ArmyClash.Core.Units;
using UnityEngine;

namespace ArmyClash.Views
{
    public sealed class ArmySpawnerService
    {
        private readonly Transform _leftRoot;
        private readonly Transform _rightRoot;
        private readonly UnitViewPool _pool;
        private readonly UnitStatsCalculator _statsCalculator;
        private readonly float _attackRange;
        private readonly List<UnitView> _activeViews = new List<UnitView>(40);
        private int _nextUnitId;

        public ArmySpawnerService(
            Transform leftRoot,
            Transform rightRoot,
            UnitViewPool pool,
            UnitStatsCalculator statsCalculator,
            float attackRange)
        {
            _leftRoot = leftRoot;
            _rightRoot = rightRoot;
            _pool = pool;
            _statsCalculator = statsCalculator;
            _attackRange = attackRange;
        }

        public List<CombatUnit> SpawnArmy(
            ArmyTemplate template,
            Vector3 centerPosition,
            float spacingX,
            float spacingZ)
        {
            var units = new List<CombatUnit>(template.Units.Count);
            var root = template.Side == ArmySide.Left ? _leftRoot : _rightRoot;
            var rowSize = Mathf.CeilToInt(Mathf.Sqrt(template.Units.Count));
            var rowCount = Mathf.CeilToInt((float)template.Units.Count / rowSize);
            var halfWidth = (rowSize - 1) * 0.5f;
            var halfHeight = (rowCount - 1) * 0.5f;

            for (var i = 0; i < template.Units.Count; i++)
            {
                var archetype = template.Units[i];
                var stats = _statsCalculator.Calculate(archetype);
                var col = i % rowSize;
                var row = i / rowSize;
                var x = (col - halfWidth) * spacingX;
                var z = (row - halfHeight) * spacingZ;
                var position = centerPosition + new Vector3(x, 0f, z);
                var view = _pool.Rent(root);
                view.transform.SetParent(root, true);
                view.SetWorldPosition(position);
                view.gameObject.name = $"{template.Side}_Unit_{i}";
                view.Initialize(archetype, template.Side, stats.Hp);
                var priorityOffset = template.Side == ArmySide.Left ? 10 : 55;
                view.ConfigureForBattle(stats, _attackRange, priorityOffset + i % 40);
                _activeViews.Add(view);

                if (template.Side == ArmySide.Left)
                {
                    view.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                }
                else
                {
                    view.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
                }

                var unit = new CombatUnit(++_nextUnitId, template.Side, archetype, stats, view);
                units.Add(unit);
            }

            return units;
        }

        public void ResetAll()
        {
            for (var i = 0; i < _activeViews.Count; i++)
            {
                _pool.Release(_activeViews[i]);
            }

            _activeViews.Clear();
        }

        public void ReleaseView(UnitView view)
        {
            if (view == null)
            {
                return;
            }

            _activeViews.Remove(view);
            _pool.Release(view);
        }
    }
}
