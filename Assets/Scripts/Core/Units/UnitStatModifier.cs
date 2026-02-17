using System;
using UnityEngine;

namespace ArmyClash.Core.Units
{
    [Serializable]
    public struct UnitStatModifier
    {
        [SerializeField] private float hp;
        [SerializeField] private float atk;
        [SerializeField] private float speed;
        [SerializeField] private float attackInterval;

        public float Hp => hp;
        public float Atk => atk;
        public float Speed => speed;
        public float AttackInterval => attackInterval;

        public UnitStatModifier(float hp, float atk, float speed, float attackInterval)
        {
            this.hp = hp;
            this.atk = atk;
            this.speed = speed;
            this.attackInterval = attackInterval;
        }
    }
}
