using System.Collections.Generic;
using ArmyClash.Core.Units;

namespace ArmyClash.Core.Battle
{
    public sealed class ArmyTemplate
    {
        private readonly List<UnitArchetype> _units;
        public ArmySide Side { get; }
        public IReadOnlyList<UnitArchetype> Units => _units;

        public ArmyTemplate(ArmySide side, IReadOnlyList<UnitArchetype> units)
        {
            Side = side;
            _units = new List<UnitArchetype>(units);
        }

        public bool TryMerge(int sourceIndex, int targetIndex)
        {
            if (sourceIndex < 0 || sourceIndex >= _units.Count || targetIndex < 0 || targetIndex >= _units.Count)
            {
                return false;
            }

            if (sourceIndex == targetIndex)
            {
                return false;
            }

            var source = _units[sourceIndex];
            var target = _units[targetIndex];
            if (!source.CanMergeWith(target))
            {
                return false;
            }

            var merged = target.WithLevel(target.Level + 1);
            _units[targetIndex] = merged;
            _units.RemoveAt(sourceIndex);
            return true;
        }
    }
}
