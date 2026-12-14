using UnityEngine;
using System;

namespace MetroPulse
{
    public enum MissionMetric { CollectCoins, RunDistance, CompleteRuns }

    [Serializable]
    public class Mission
    {
        public string missionId;
        public string title;
        public MissionMetric metric;
        public int target = 100;
        public int rewardCoins = 50;
    }

    /// <summary>Local mission progression. Daily reset and server validation are future backend work.</summary>
    public class MissionSystem : MonoBehaviour
    {
        [SerializeField] Mission[] missions;
        public event Action<Mission, int, bool> ProgressChanged;

        public int GetProgress(Mission m) => PlayerPrefs.GetInt("mpwr_mission_" + m.missionId, 0);
        public bool IsClaimed(Mission m) => PlayerPrefs.GetInt("mpwr_claimed_" + m.missionId, 0) == 1;

        public void AddProgress(MissionMetric metric, int amount)
        {
            if (amount <= 0 || missions == null) return;
            foreach (Mission m in missions)
            {
                if (m == null || m.metric != metric || IsClaimed(m)) continue;
                int value = Mathf.Min(m.target, GetProgress(m) + amount);
                PlayerPrefs.SetInt("mpwr_mission_" + m.missionId, value);
                ProgressChanged?.Invoke(m, value, value >= m.target);
            }
            PlayerPrefs.Save();
        }

        public bool Claim(Mission m)
        {
            if (m == null || IsClaimed(m) || GetProgress(m) < m.target) return false;
            PlayerPrefs.SetInt("mpwr_claimed_" + m.missionId, 1);
            PlayerPrefs.Save();
            if (PlayerProfile.Instance) PlayerProfile.Instance.AddCoins(m.rewardCoins);
            return true;
        }
    }
}
