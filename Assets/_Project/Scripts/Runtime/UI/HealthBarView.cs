using Game.Core.Damage;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Provisional HUD bar for a <see cref="Health"/>. Updates only when health changes.</summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class HealthBarView : MonoBehaviour
    {
        [SerializeField] private Health health;

        [Tooltip("Sprite for the bar. A Filled image needs a sprite to fill.")]
        [SerializeField] private Sprite barSprite;

        [SerializeField] private Vector2 barSize = new Vector2(300f, 16f);
        [SerializeField] private Color backgroundColor = new Color(0f, 0f, 0f, 0.5f);
        [SerializeField] private Color fillColor = new Color(0.75f, 0.1f, 0.1f, 1f);

        private Image _fill;

        // Built in Awake so the bar exists before OnEnable subscribes and any change can reach it.
        private void Awake()
        {
            _fill = HudBar.Create("Health", transform, barSprite, barSize, backgroundColor, fillColor);
        }

        // Event-driven, unlike the dash charges: health only changes on a hit or a heal, never on its own.
        private void OnEnable() => health.Changed += Refresh;

        private void OnDisable() => health.Changed -= Refresh;

        // Start runs after every Awake, so the player's max health is already applied.
        private void Start() => Refresh(health.Current, health.Max);

        private void Refresh(float current, float max) => _fill.fillAmount = current / max;
    }
}
