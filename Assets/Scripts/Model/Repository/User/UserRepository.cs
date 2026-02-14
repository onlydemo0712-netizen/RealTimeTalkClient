using System;
using System.Threading.Tasks;
using XPlan.Observe;

namespace Granden.ElderCareAI
{
    public class UserRepository : IUserRepository
    {
        public UserData User { get; set; }
        public BackToLobbyState lobbyState { get; set; }
        private TimeZoneInfo _taiwanTimeZone;

        public UserRepository()
        {
            User            = new UserData();
            lobbyState      = BackToLobbyState.OnlyLobby;
            _taiwanTimeZone = null;
        }

        public async Task<UserData> RequestUserData(string accessToken)
        {
            if (User.IsValid())
            {
                return User;
            }

            if (string.IsNullOrEmpty(accessToken))
            {
                return new UserData();
            }

            UserDataResponse response = await new RequestUserDataAPI(accessToken).SendAsync<UserDataResponse>();

            User.id                     = response.UserId;
            User.DailyLimit             = response.DailyLimit;
            User.DailySentenceCounts    = response.DailySentenceCounts;

            return User;
        }

        public void Clear()
        {
            User.Clear();
        }

        public int GetQuota()
        {
            if (!User.IsValid())
            {
                return 0;
            }

            string taiwanNow = GetDayKeyTaiwan();

            if (!User.DailySentenceCounts.TryGetValue(taiwanNow, out int v))
            {
                User.DailySentenceCounts.Add(taiwanNow, 0);

                return User.DailyLimit;
            }

            return User.DailyLimit - v;
        }

        public bool IsOverQuota()
        {
            return GetQuota() <= 0;
        }

        /********************
         * 其他
         * *****************/
        private TimeZoneInfo GetTaiwanTimeZone()
        {
            if (_taiwanTimeZone == null) 
            {
                _taiwanTimeZone = TimeZoneInfo.CreateCustomTimeZone
                    (
                        "Taiwan",
                        TimeSpan.FromHours(8),
                        "Taiwan Time",
                        "Taiwan Time"
                    );
            }

            return _taiwanTimeZone;
        }

        private string GetDayKeyTaiwan()
        {            
            var taiwanNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, GetTaiwanTimeZone());
            return taiwanNow.ToString("yyyyMMdd");
        }
    }
}
