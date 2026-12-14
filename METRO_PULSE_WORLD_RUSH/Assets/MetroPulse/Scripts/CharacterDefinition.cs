using UnityEngine;

namespace MetroPulse
{
    [CreateAssetMenu(menuName = "Metro Pulse/Character Definition")]
    public class CharacterDefinition : ScriptableObject
    {
        public string characterId = "kai";
        public string displayName = "Kai";
        [TextArea] public string description;
        public int unlockCost;
        public RuntimeAnimatorController animator;
        public GameObject characterPrefab;
        public Color signatureColor = Color.cyan;
    }
}
