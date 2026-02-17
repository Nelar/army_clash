using System;
using System.Collections.Generic;
using ArmyClash.Core.Units;
using UnityEngine;

namespace ArmyClash.Core.Battle
{
    public sealed class BattleSimulationService
    {
        private readonly List<CombatUnit> _leftUnits = new List<CombatUnit>();
        private readonly List<CombatUnit> _rightUnits = new List<CombatUnit>();
        private readonly float _attackRange;
        private bool _isRunning;

        public bool IsRunning => _isRunning;
        public ArmySide? Winner { get; private set; }

        public BattleSimulationService(float attackRange)
        {
            _attackRange = attackRange;
        }

        public void Initialize(IReadOnlyList<CombatUnit> left, IReadOnlyList<CombatUnit> right)
        {
            _leftUnits.Clear();
            _rightUnits.Clear();
            _leftUnits.AddRange(left);
            _rightUnits.AddRange(right);
            Winner = null;
            _isRunning = true;
        }

        public void Stop()
        {
            _isRunning = false;
        }

        public void Tick(float deltaTime)
        {
            if (!_isRunning)
            {
                return;
            }

            RunSideTick(_leftUnits, _rightUnits, deltaTime);
            RunSideTick(_rightUnits, _leftUnits, deltaTime);
            ResolveWinner();
        }

        private void RunSideTick(List<CombatUnit> ownUnits, List<CombatUnit> enemyUnits, float deltaTime)
        {
            for (var i = 0; i < ownUnits.Count; i++)
            {
                var unit = ownUnits[i];
                if (!unit.IsAlive)
                {
                    continue;
                }

                if (unit.CurrentTarget == null || !unit.CurrentTarget.IsAlive)
                {
                    unit.CurrentTarget = FindNearestEnemy(unit, enemyUnits);
                }

                var target = unit.CurrentTarget;
                if (target == null)
                {
                    unit.View.StopMoving();
                    continue;
                }

                unit.TickCooldown(deltaTime);
                var distance = GetDistanceXZ(unit.Position, target.Position);

                if (distance > _attackRange)
                {
                    if (unit.View.CanUseNavMesh())
                    {
                        unit.View.MoveTo(target.Position);
                    }
                    else
                    {
                        var moveStep = unit.Stats.Speed * deltaTime;
                        if (moveStep > 0f)
                        {
                            MoveTowardsInXZ(unit.View.transform, target.Position, moveStep);
                        }
                    }

                    continue;
                }

                unit.View.StopMoving();
                unit.View.FaceTarget(target.Position);

                if (unit.AttackCooldown > 0f)
                {
                    continue;
                }

                target.ReceiveDamage(unit.Stats.Atk);
                unit.ResetAttackCooldown();
            }
        }

        private static float GetDistanceXZ(Vector3 from, Vector3 to)
        {
            var delta = to - from;
            delta.y = 0f;
            return delta.magnitude;
        }

        private static void MoveTowardsInXZ(Transform source, Vector3 targetWorldPosition, float maxStep)
        {
            var from = source.position;
            var to = targetWorldPosition;
            to.y = from.y;
            source.position = Vector3.MoveTowards(from, to, maxStep);
        }

        private CombatUnit FindNearestEnemy(CombatUnit unit, List<CombatUnit> enemies)
        {
            CombatUnit nearest = null;
            var nearestDistanceSq = float.MaxValue;
            var position = unit.Position;

            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (!enemy.IsAlive)
                {
                    continue;
                }

                var sqrDistance = (enemy.Position - position).sqrMagnitude;
                if (sqrDistance < nearestDistanceSq)
                {
                    nearest = enemy;
                    nearestDistanceSq = sqrDistance;
                }
            }

            return nearest;
        }

        private void ResolveWinner()
        {
            var leftAlive = HasAlive(_leftUnits);
            var rightAlive = HasAlive(_rightUnits);

            if (!leftAlive && !rightAlive)
            {
                Winner = null;
                _isRunning = false;
                return;
            }

            if (!leftAlive)
            {
                Winner = ArmySide.Right;
                _isRunning = false;
                return;
            }

            if (!rightAlive)
            {
                Winner = ArmySide.Left;
                _isRunning = false;
            }
        }

        private static bool HasAlive(List<CombatUnit> units)
        {
            for (var i = 0; i < units.Count; i++)
            {
                if (units[i].IsAlive)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
