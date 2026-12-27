using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Builds the provisional HUD bars from code: a background image with a horizontally filled child.</summary>
    public static class HudBar
    {
        /// <summary>Creates the bar and returns its fill image, whose <c>fillAmount</c> drives the bar.</summary>
        public static Image Create(
            string name, Transform parent, Sprite sprite, Vector2 size, Color backgroundColor, Color fillColor)
        {
            Image background = CreateImage(name, parent, sprite, backgroundColor);
            background.rectTransform.sizeDelta = size;

            Image fill = CreateImage("Fill", background.transform, sprite, fillColor);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = Vector2.one;
            fill.rectTransform.sizeDelta = Vector2.zero;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            return fill;
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }
    }
}
