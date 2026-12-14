using System;
using System.Threading.Tasks;

namespace MetroPulse.Online
{
    // Provider-independent contracts. No live server is included or implied.
    [Serializable] public class RunSubmission
    {
        public string playerId;
        public string buildVersion;
        public int distance;
        public int coins;
        public long clientTimestampUtc;
    }

    [Serializable] public class LeaderboardEntry
    {
        public string displayName;
        public int distance;
        public int rank;
    }

    public interface IPlayerBackend
    {
        Task<bool> SignInGuestAsync();
        Task<bool> SaveProfileAsync(string profileJson);
        Task<LeaderboardEntry[]> GetLeaderboardAsync(int limit);
        Task<bool> SubmitRunAsync(RunSubmission run);
    }

    public interface IRealtimeRaceTransport
    {
        Task<bool> ConnectAsync(string roomCode);
        Task SendInputAsync(int lane, bool jump, bool slide);
        Task DisconnectAsync();
    }
}
