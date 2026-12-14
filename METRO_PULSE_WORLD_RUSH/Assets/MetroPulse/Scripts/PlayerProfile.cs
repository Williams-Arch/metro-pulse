using UnityEngine;

namespace MetroPulse
{
    /// <summary>Local prototype profile. Replace with a server-backed profile for production.</summary>
    public class PlayerProfile : MonoBehaviour
    {
        public static PlayerProfile Instance { get; private set; }
        const string CoinsKey = "mpwr_coins";
        const string BestKey = "mpwr_best";
        const string CharacterKey = "mpwr_character";
        const string BoardKey = "mpwr_board";

        public int Coins { get; private set; }
        public int BestDistance { get; private set; }
        public string SelectedCharacterId { get; private set; }
        public string SelectedBoardId { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Coins = PlayerPrefs.GetInt(CoinsKey, 0);
            BestDistance = PlayerPrefs.GetInt(BestKey, 0);
            SelectedCharacterId = PlayerPrefs.GetString(CharacterKey, "kai");
            SelectedBoardId = PlayerPrefs.GetString(BoardKey, "pulse-board");
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
            Save();
        }

        public bool TrySpendCoins(int amount)
        {
            if (amount < 0 || Coins < amount) return false;
            Coins -= amount;
            Save();
            return true;
        }

        public void SetSelection(string characterId, string boardId)
        {
            if (!string.IsNullOrWhiteSpace(characterId)) SelectedCharacterId = characterId;
            if (!string.IsNullOrWhiteSpace(boardId)) SelectedBoardId = boardId;
            Save();
        }

        public void SubmitRun(int distance)
        {
            if (distance > BestDistance) BestDistance = distance;
            Save();
        }

        void Save()
        {
            PlayerPrefs.SetInt(CoinsKey, Coins);
            PlayerPrefs.SetInt(BestKey, BestDistance);
            PlayerPrefs.SetString(CharacterKey, SelectedCharacterId);
            PlayerPrefs.SetString(BoardKey, SelectedBoardId);
            PlayerPrefs.Save();
        }
    }
}
