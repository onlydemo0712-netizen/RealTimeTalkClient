using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Granden.ElderCareAI
{   
    public enum BackToLobbyState
    {
        OnlyLobby,
        InChatList,
        InInfoGuide,
    }

    public class UserData
    {
        public string id = string.Empty;
        public int DailyLimit { get; set; }
        public Dictionary<string, int> DailySentenceCounts {get; set;}

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(id);
        }

        public void Clear()
        {
            id = string.Empty;
            DailySentenceCounts.Clear();
        }
    }

    public interface IUserRepository
    {
        UserData User { get; set; }
        BackToLobbyState lobbyState { get; set; }
        Task<UserData> RequestUserData(string accessToken);
        void Clear();
        int GetQuota();
        bool IsOverQuota();
    }
}
