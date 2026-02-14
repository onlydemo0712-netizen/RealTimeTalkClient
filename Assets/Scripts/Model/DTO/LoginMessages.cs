using System;
using XPlan.Observe;

namespace Granden.ElderCareAI
{
    public class SkipLoginMsg : MessageBase<bool>
    {
        public SkipLoginMsg()
        {
        }
    }

    public class AccountLoginMsg : MessageBase<LoginResult>
    {
        public string accountName;
        public string loginPW;

        public AccountLoginMsg(string accountName, string loginPW)
        {
            this.accountName    = accountName;
            this.loginPW        = loginPW;
        }
    }

    public class AccountLoginRetMsg : MessageBase<LoginResult>
    {
        public string accountName;
        public string loginPW;

        public AccountLoginRetMsg(string accountName, string loginPW)
        {
            this.accountName = accountName;
            this.loginPW = loginPW;
        }
    }

    public class AfterAuthDoneMsg : MessageBase<bool>
    {
        public AfterAuthDoneMsg()
        {
        }
    }
}
