using System;
using System.Collections.Generic;

namespace Granden.ElderCareAI
{
    public class UserDataRequest
    {

    }

    public class UserDataResponse
    {
        public string UserId { get; set; }
        public int DailyLimit { get; set; }
        public Dictionary<string, int> DailySentenceCounts { get; set; }
        public UserDataResponse(string userId) 
        { 
            this.UserId = userId;
        }
    }

    public class ActivityTrackRequest
    {
        public List<ActivityTrackItem> Items { get; set; } = new();
    }

    public class ActivityTrackItem
    {
        public string Feature { get; set; } = string.Empty;
        public long Timestamp { get; set; } // Unix ms
    }
}
