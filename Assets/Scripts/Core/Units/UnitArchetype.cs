namespace ArmyClash.Core.Units
{
    public readonly struct UnitArchetype
    {
        public UnitShape Shape { get; }
        public UnitSize Size { get; }
        public UnitColor Color { get; }
        public int Level { get; }

        public UnitArchetype(UnitShape shape, UnitSize size, UnitColor color, int level)
        {
            Shape = shape;
            Size = size;
            Color = color;
            Level = level < 1 ? 1 : level;
        }

        public bool CanMergeWith(UnitArchetype other)
        {
            return Shape == other.Shape
                   && Size == other.Size
                   && Color == other.Color
                   && Level == other.Level;
        }

        public UnitArchetype WithLevel(int level)
        {
            return new UnitArchetype(Shape, Size, Color, level);
        }
    }
}
