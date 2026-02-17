using UnityEngine;

namespace ArmyClash.Configs
{
    [CreateAssetMenu(fileName = "BattleConfig", menuName = "ArmyClash/Configs/Battle")]
    public sealed class BattleConfig : ScriptableObject
    {
        [SerializeField] private int armySize = 20;
        [SerializeField] private float attackRange = 1.4f;
        [SerializeField] private float unitSpacingX = 2.2f;
        [SerializeField] private float unitSpacingZ = 2.2f;
        [SerializeField] private int prewarmPoolCount = 40;
        [SerializeField] private float mergeSnapDistance = 2.25f;
        [SerializeField] private float mergePulseScale = 1.18f;
        [SerializeField] private float mergePulseDuration = 0.18f;

        public int ArmySize => Mathf.Max(1, armySize);
        public float AttackRange => Mathf.Max(0.1f, attackRange);
        public float UnitSpacingX => Mathf.Max(0.1f, unitSpacingX);
        public float UnitSpacingZ => Mathf.Max(0.1f, unitSpacingZ);
        public int PrewarmPoolCount => Mathf.Max(ArmySize * 2, prewarmPoolCount);
        public float MergeSnapDistance => Mathf.Max(0.1f, mergeSnapDistance);
        public float MergePulseScale => Mathf.Max(1f, mergePulseScale);
        public float MergePulseDuration => Mathf.Max(0.05f, mergePulseDuration);
    }
}
