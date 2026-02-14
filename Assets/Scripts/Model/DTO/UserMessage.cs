using XPlan.Observe;

namespace Granden.ElderCareAI
{
    public class UserIdChangeMsg : MessageBase
    {
        public string id;

        public UserIdChangeMsg(string id)
        {
            this.id = id;

            Send();
        }
    }

    public class ClearUserDataMsg : MessageBase
    {
        public ClearUserDataMsg()
        {

        }
    }
}
