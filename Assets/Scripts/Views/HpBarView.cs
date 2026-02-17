using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArmyClash.Views
{
    public sealed class HpBarView : MonoBehaviour
    {
        [SerializeField] private RectTransform fillRect;
        [SerializeField] private Image fillImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI levelText;

        private float _baseFillWidth;

        private void Awake()
        {
            if (fillRect != null)
            {
                _baseFillWidth = fillRect.sizeDelta.x;
            }

            if (fillImage != null)
            {
                fillImage.raycastTarget = false;
            }

            if (backgroundImage != null)
            {
                backgroundImage.raycastTarget = false;
            }

            if (levelText != null)
            {
                levelText.raycastTarget = false;
            }
        }

        public void SetColors(Color fillColor, Color backgroundColor)
        {
            if (fillImage != null)
            {
                fillImage.color = fillColor;
            }

            if (backgroundImage != null)
            {
                backgroundImage.color = backgroundColor;
            }
        }

        public void SetValue(float ratio)
        {
            if (fillRect == null)
            {
                return;
            }

            if (_baseFillWidth <= 0f)
            {
                _baseFillWidth = fillRect.sizeDelta.x;
            }

            var clamped = Mathf.Clamp01(ratio);
            var size = fillRect.sizeDelta;
            size.x = _baseFillWidth * clamped;
            fillRect.sizeDelta = size;
        }

        public void SetScreenPosition(Vector3 screenPosition, bool visible)
        {
            gameObject.SetActive(visible);
            if (!visible)
            {
                return;
            }

            transform.position = screenPosition;
        }

        public void SetLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Lv.{level}";
            }
        }
    }
}
