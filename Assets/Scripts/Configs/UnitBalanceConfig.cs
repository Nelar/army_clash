using System;
using System.Collections.Generic;
using ArmyClash.Core.Units;
using UnityEngine;

namespace ArmyClash.Configs
{
    [CreateAssetMenu(fileName = "UnitBalanceConfig", menuName = "ArmyClash/Configs/Unit Balance")]
    public sealed class UnitBalanceConfig : ScriptableObject
    {
        [SerializeField] private float baseHp = 100f;
        [SerializeField] private float baseAtk = 10f;
        [SerializeField] private float baseSpeed = 10f;
        [SerializeField] private float baseAttackInterval = 1f;
        [SerializeField] private UnitStatModifier levelStepModifier = new UnitStatModifier(20f, 5f, 1f, -0.03f);
        [SerializeField] private List<ShapeModifierPreset> shapeModifiers = new List<ShapeModifierPreset>();
        [SerializeField] private List<SizeModifierPreset> sizeModifiers = new List<SizeModifierPreset>();
        [SerializeField] private List<ColorModifierPreset> colorModifiers = new List<ColorModifierPreset>();

        private Dictionary<UnitShape, UnitStatModifier> _shapeMap;
        private Dictionary<UnitSize, UnitStatModifier> _sizeMap;
        private Dictionary<UnitColor, UnitStatModifier> _colorMap;

        public UnitStats BaseStats => new UnitStats(baseHp, baseAtk, baseSpeed, baseAttackInterval);

        public bool TryGetShapeModifier(UnitShape shape, out UnitStatModifier modifier)
        {
            if (_shapeMap == null)
            {
                BuildMaps();
            }

            return _shapeMap.TryGetValue(shape, out modifier);
        }

        public bool TryGetSizeModifier(UnitSize size, out UnitStatModifier modifier)
        {
            if (_sizeMap == null)
            {
                BuildMaps();
            }

            return _sizeMap.TryGetValue(size, out modifier);
        }

        public bool TryGetColorModifier(UnitColor color, out UnitStatModifier modifier)
        {
            if (_colorMap == null)
            {
                BuildMaps();
            }

            return _colorMap.TryGetValue(color, out modifier);
        }

        public UnitStatModifier GetLevelModifier(int level)
        {
            var clampedLevel = level < 1 ? 1 : level;
            var stepCount = clampedLevel - 1;
            if (stepCount <= 0)
            {
                return new UnitStatModifier(0f, 0f, 0f, 0f);
            }

            return new UnitStatModifier(
                levelStepModifier.Hp * stepCount,
                levelStepModifier.Atk * stepCount,
                levelStepModifier.Speed * stepCount,
                levelStepModifier.AttackInterval * stepCount
            );
        }

        private void OnEnable()
        {
            BuildMaps();
        }

        private void BuildMaps()
        {
            _shapeMap = new Dictionary<UnitShape, UnitStatModifier>();
            _sizeMap = new Dictionary<UnitSize, UnitStatModifier>();
            _colorMap = new Dictionary<UnitColor, UnitStatModifier>();

            for (var i = 0; i < shapeModifiers.Count; i++)
            {
                var item = shapeModifiers[i];
                _shapeMap[item.Shape] = item.Modifier;
            }

            for (var i = 0; i < sizeModifiers.Count; i++)
            {
                var item = sizeModifiers[i];
                _sizeMap[item.Size] = item.Modifier;
            }

            for (var i = 0; i < colorModifiers.Count; i++)
            {
                var item = colorModifiers[i];
                _colorMap[item.Color] = item.Modifier;
            }
        }
    }

    [Serializable]
    public struct ShapeModifierPreset
    {
        public UnitShape Shape;
        public UnitStatModifier Modifier;
    }

    [Serializable]
    public struct SizeModifierPreset
    {
        public UnitSize Size;
        public UnitStatModifier Modifier;
    }

    [Serializable]
    public struct ColorModifierPreset
    {
        public UnitColor Color;
        public UnitStatModifier Modifier;
    }
}
