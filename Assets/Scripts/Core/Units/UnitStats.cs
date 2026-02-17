using UnityEngine;

namespace ArmyClash.Core.Units
{
    public readonly struct UnitStats
    {
        public float Hp { get; }
        public float Atk { get; }
        public float Speed { get; }
        public float AttackInterval { get; }

        public UnitStats(float hp, float atk, float speed, float attackInterval)
        {
            Hp = Mathf.Max(1f, hp);
            Atk = Mathf.Max(1f, atk);
            Speed = Mathf.Max(0.1f, speed);
            AttackInterval = Mathf.Max(0.1f, attackInterval);
        }

        public static UnitStats operator +(UnitStats value, UnitStatModifier modifier)
        {
            return new UnitStats(
                value.Hp + modifier.Hp,
                value.Atk + modifier.Atk,
                value.Speed + modifier.Speed,
                value.AttackInterval + modifier.AttackInterval
            );
        }
    }
}
