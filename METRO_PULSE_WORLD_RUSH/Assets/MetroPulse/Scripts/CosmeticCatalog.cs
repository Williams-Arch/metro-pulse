using UnityEngine;
using System.Collections.Generic;

namespace MetroPulse
{
    public class CosmeticCatalog : MonoBehaviour
    {
        [SerializeField] List<CharacterDefinition> characters = new List<CharacterDefinition>();
        [SerializeField] List<SkateboardDefinition> boards = new List<SkateboardDefinition>();

        public IReadOnlyList<CharacterDefinition> Characters => characters;
        public IReadOnlyList<SkateboardDefinition> Boards => boards;

        public bool UnlockCharacter(CharacterDefinition item)
        {
            if (!item || item.unlockCost < 0) return false;
            string key = "mpwr_char_unlocked_" + item.characterId;
            if (PlayerPrefs.GetInt(key, item.unlockCost == 0 ? 1 : 0) == 1) return true;
            if (!PlayerProfile.Instance || !PlayerProfile.Instance.TrySpendCoins(item.unlockCost)) return false;
            PlayerPrefs.SetInt(key, 1); PlayerPrefs.Save(); return true;
        }

        public bool UnlockBoard(SkateboardDefinition item)
        {
            if (!item || item.unlockCost < 0) return false;
            string key = "mpwr_board_unlocked_" + item.boardId;
            if (PlayerPrefs.GetInt(key, item.unlockCost == 0 ? 1 : 0) == 1) return true;
            if (!PlayerProfile.Instance || !PlayerProfile.Instance.TrySpendCoins(item.unlockCost)) return false;
            PlayerPrefs.SetInt(key, 1); PlayerPrefs.Save(); return true;
        }

        public bool IsCharacterUnlocked(CharacterDefinition item) =>
            item && PlayerPrefs.GetInt("mpwr_char_unlocked_" + item.characterId, item.unlockCost == 0 ? 1 : 0) == 1;

        public bool IsBoardUnlocked(SkateboardDefinition item) =>
            item && PlayerPrefs.GetInt("mpwr_board_unlocked_" + item.boardId, item.unlockCost == 0 ? 1 : 0) == 1;
    }
}
