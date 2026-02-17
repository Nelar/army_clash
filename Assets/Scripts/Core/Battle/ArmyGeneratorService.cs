using System;
using System.Collections.Generic;
using ArmyClash.Core.Units;

namespace ArmyClash.Core.Battle
{
    public sealed class ArmyGeneratorService
    {
        public ArmyTemplate Generate(ArmySide side, int unitCount, Random random)
        {
            var result = new List<UnitArchetype>(unitCount);
            var shapes = (UnitShape[])Enum.GetValues(typeof(UnitShape));
            var sizes = (UnitSize[])Enum.GetValues(typeof(UnitSize));
            var colors = (UnitColor[])Enum.GetValues(typeof(UnitColor));

            for (var i = 0; i < unitCount; i++)
            {
                var archetype = new UnitArchetype(shapes[random.Next(shapes.Length)],
                    sizes[random.Next(sizes.Length)], colors[random.Next(colors.Length)], 1);

                result.Add(archetype);
            }

            return new ArmyTemplate(side, result);
        }
    }
}
