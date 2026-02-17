using System;
using ArmyClash.Configs;

namespace ArmyClash.Core.Units
{
    public sealed class UnitStatsCalculator
    {
        private readonly UnitBalanceConfig _balanceConfig;

        public UnitStatsCalculator(UnitBalanceConfig balanceConfig)
        {
            _balanceConfig = balanceConfig;
        }

        public UnitStats Calculate(UnitArchetype archetype)
        {
            if (!_balanceConfig.TryGetShapeModifier(archetype.Shape, out var shapeModifier))
            {
                throw new ArgumentOutOfRangeException(nameof(archetype), $"Unsupported shape: {archetype.Shape}");
            }

            if (!_balanceConfig.TryGetSizeModifier(archetype.Size, out var sizeModifier))
            {
                throw new ArgumentOutOfRangeException(nameof(archetype), $"Unsupported size: {archetype.Size}");
            }

            if (!_balanceConfig.TryGetColorModifier(archetype.Color, out var colorModifier))
            {
                throw new ArgumentOutOfRangeException(nameof(archetype), $"Unsupported color: {archetype.Color}");
            }

            var levelModifier = _balanceConfig.GetLevelModifier(archetype.Level);
            return _balanceConfig.BaseStats + shapeModifier + sizeModifier + colorModifier + levelModifier;
        }
    }
}
