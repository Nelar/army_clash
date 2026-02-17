using System;
using System.Collections.Generic;
using ArmyClash.Core.Units;
using UnityEngine;

namespace ArmyClash.Configs
{
    [CreateAssetMenu(fileName = "UnitVisualConfig", menuName = "ArmyClash/Configs/Unit Visual")]
    public sealed class UnitVisualConfig : ScriptableObject
    {
        [SerializeField] private float smallScale = 0.8f;
        [SerializeField] private float bigScale = 1.4f;
        [SerializeField] private List<UnitColorPreset> colors = new List<UnitColorPreset>();
        [SerializeField] private Color leftArmyHpBarColor = new Color(0.1f, 0.75f, 1f, 1f);
        [SerializeField] private Color rightArmyHpBarColor = new Color(1f, 0.35f, 0.35f, 1f);
        [SerializeField] private Color hpBarBackgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.95f);

        private Dictionary<UnitColor, Color> _colorMap;

        public float SmallScale => Mathf.Max(0.1f, smallScale);
        public float BigScale => Mathf.Max(0.1f, bigScale);
        public Color HpBarBackgroundColor => hpBarBackgroundColor;

        public bool TryGetColor(UnitColor color, out Color result)
        {
            if (_colorMap == null)
            {
                BuildMap();
            }

            return _colorMap.TryGetValue(color, out result);
        }

        public bool TryGetArmyHpBarColor(ArmySide side, out Color result)
        {
            if (side == ArmySide.Left)
            {
                result = leftArmyHpBarColor;
                return true;
            }

            if (side == ArmySide.Right)
            {
                result = rightArmyHpBarColor;
                return true;
            }

            result = Color.white;
            return false;
        }

        private void OnEnable()
        {
            BuildMap();
        }

        private void BuildMap()
        {
            _colorMap = new Dictionary<UnitColor, Color>();
            for (var i = 0; i < colors.Count; i++)
            {
                _colorMap[colors[i].Color] = colors[i].ColorValue;
            }
        }
    }

    [Serializable]
    public struct UnitColorPreset
    {
        public UnitColor Color;
        public Color ColorValue;
    }
}
