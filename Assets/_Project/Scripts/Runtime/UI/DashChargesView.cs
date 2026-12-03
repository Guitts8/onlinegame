using Game.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Provisional HUD for the dash charges: one bar per charge, and the charge being recharged fills up over time.
    /// The bars are built from code at startup, so their count always matches the dash config.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class DashChargesView : MonoBehaviour
    {
        [SerializeField] private PlayerDash dash;

        [Tooltip("Sprite for the bars. A Filled image needs a sprite to fill.")]
        [SerializeField] private Sprite barSprite;

        [SerializeField] private Vector2 barSize = new Vector2(60f, 10f);
        [SerializeField, Min(0f)] private float spacing = 8f;
        [SerializeField] private Color backgroundColor = new Color(0f, 0f, 0f, 0.5f);
        [SerializeField] private Color readyColor = Color.white;
        [SerializeField] private Color rechargingColor = new Color(1f, 1f, 1f, 0.35f);

        private Image[] _fills;

        // Start, not Awake: the charges are created in PlayerDash.Awake, and Start runs after every Awake.
        private void Start()
        {
            int count = dash.Charges.Max;
            _fills = new Image[count];
            float totalWidth = count * barSize.x + (count - 1) * spacing;

            for (int i = 0; i < count; i++)
            {
                Image background = CreateImage("Charge", transform, backgroundColor);
                background.rectTransform.sizeDelta = barSize;
                float x = -totalWidth / 2f + barSize.x / 2f + i * (barSize.x + spacing);
                background.rectTransform.anchoredPosition = new Vector2(x, 0f);

                Image fill = CreateImage("Fill", background.transform, readyColor);
                fill.rectTransform.anchorMin = Vector2.zero;
                fill.rectTransform.anchorMax = Vector2.one;
                fill.rectTransform.sizeDelta = Vector2.zero;
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Horizontal;
                _fills[i] = fill;
            }
        }

        // Polled instead of event-driven: the recharging bar changes every frame anyway.
        // Image only rebuilds its mesh when a value actually changes, so assigning every frame is cheap.
        private void Update()
        {
            DashCharges charges = dash.Charges;
            for (int i = 0; i < _fills.Length; i++)
            {
                bool ready = i < charges.Current;
                bool recharging = i == charges.Current;
                _fills[i].fillAmount = ready ? 1f : recharging ? charges.RechargeProgress : 0f;
                _fills[i].color = ready ? readyColor : rechargingColor;
            }
        }

        private Image CreateImage(string objectName, Transform parent, Color color)
        {
            var go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = barSprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }
    }
}
