using UnityEngine;

namespace Game.Player
{
    /// <summary>Tuning values for the dash and the stamina charges that limit it.</summary>
    [CreateAssetMenu(fileName = "DashConfig", menuName = "Game/Dash Config")]
    public sealed class DashConfig : ScriptableObject
    {
        [Header("Charges")]
        [Tooltip("How many dashes can be stored.")]
        [SerializeField, Min(1)] private int maxCharges = 3;

        [Tooltip("Seconds to recharge one charge. Charges recharge one at a time, always, even while grabbed.")]
        [SerializeField, Min(0f)] private float rechargeSeconds = 1.5f;

        [Header("Movement")]
        [Tooltip("Meters covered by one dash.")]
        [SerializeField, Min(0f)] private float distance = 6f;

        [Tooltip("Seconds a dash lasts. Speed is distance / duration.")]
        [SerializeField, Min(0.01f)] private float duration = 0.15f;

        [Tooltip("When on, a dash in the air keeps the player's height instead of falling during it.")]
        [SerializeField] private bool holdHeightInAir = true;

        [Header("Invulnerability")]
        [Tooltip("Seconds of invulnerability from the start of the dash. Can be shorter or longer than the dash itself.")]
        [SerializeField, Min(0f)] private float invulnerabilitySeconds = 0.15f;

        public int MaxCharges => maxCharges;
        public float RechargeSeconds => rechargeSeconds;
        public float Duration => duration;
        public float Speed => distance / duration;
        public bool HoldHeightInAir => holdHeightInAir;
        public float InvulnerabilitySeconds => invulnerabilitySeconds;
    }
}
