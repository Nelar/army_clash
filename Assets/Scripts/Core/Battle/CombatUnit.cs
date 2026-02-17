using ArmyClash.Core.Units;
using ArmyClash.Views;
using UnityEngine;

namespace ArmyClash.Core.Battle
{
    public sealed class CombatUnit
    {
        public int Id { get; }
        public ArmySide Side { get; }
        public UnitArchetype Archetype { get; }
        public UnitStats Stats { get; }
        public UnitView View { get; }
        public CombatUnit CurrentTarget { get; set; }

        public float CurrentHp { get; private set; }
        public float AttackCooldown { get; private set; }
        public bool IsAlive => CurrentHp > 0f && View != null;
        public Vector3 Position => View.transform.position;

        public CombatUnit(int id, ArmySide side, UnitArchetype archetype, UnitStats stats, UnitView view)
        {
            Id = id;
            Side = side;
            Archetype = archetype;
            Stats = stats;
            View = view;
            CurrentHp = stats.Hp;
            AttackCooldown = 0f;
        }

        public void TickCooldown(float deltaTime)
        {
            AttackCooldown = Mathf.Max(0f, AttackCooldown - deltaTime);
        }

        public void ResetAttackCooldown()
        {
            AttackCooldown = Stats.AttackInterval;
        }

        public void ReceiveDamage(float damage)
        {
            CurrentHp = Mathf.Max(0f, CurrentHp - damage);
            if (View != null)
            {
                View.UpdateHp(CurrentHp, Stats.Hp);
            }

            if (CurrentHp <= 0f && View != null)
            {
                View.PlayDeath();
            }
        }
    }
}
