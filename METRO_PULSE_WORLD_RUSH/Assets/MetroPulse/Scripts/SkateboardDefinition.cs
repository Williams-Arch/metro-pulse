using UnityEngine;

namespace MetroPulse
{
    public enum BoardAbility { None, CoinMagnet, ExtraShield, ScoreBoost }

    [CreateAssetMenu(menuName = "Metro Pulse/Skateboard Definition")]
    public class SkateboardDefinition : ScriptableObject
    {
        public string boardId = "pulse-board";
        public string displayName = "Pulse Board";
        public int unlockCost;
        public BoardAbility ability;
        [Min(1f)] public float abilityDuration = 5f;
        public GameObject boardPrefab;
        public Color glowColor = Color.cyan;
    }
}
