using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using XPlan.Observe;

namespace Granden.ElderCareAI
{
    public class ChangeNumOfSentencesMsg : MessageBase
    {
        public int numOfSentences = 0;
        public ChangeNumOfSentencesMsg(int num)
        {
            numOfSentences = num;
        }
    }
    public class OverQuotaMsg : MessageBase
    {
        public OverQuotaMsg()
        {
        }
    }

    public class SpeechRequestedMsg : MessageBase
    {
        public string userSpeechStr = string.Empty;
        public string aiSpeechStr   = string.Empty;

        public SpeechRequestedMsg(string userSpeechStr, string aiSpeechStr)
        {
            this.userSpeechStr  = userSpeechStr;
            this.aiSpeechStr    = aiSpeechStr;
        }
    }

    public class CreateChatRoleMsg : MessageBase
    {
        public RoleInfo roleInfo;
        public GameObject modelPrefab;

        public CreateChatRoleMsg(RoleInfo roleInfo, GameObject modelPrefab) 
        {
            this.roleInfo       = roleInfo;
            this.modelPrefab    = modelPrefab;
        }
    }

    public class AddChatRoleMsg : MessageBase
    {
        public string roleId        = string.Empty;
        public string modelId       = string.Empty;
        public string roleName      = string.Empty;
        public string description   = string.Empty;
        public bool bIsMale         = false;

        public AddChatRoleMsg(string roleId, string modelId, string name, string desc, bool b)
        {
            this.roleId         = roleId;
            this.modelId        = modelId;
            this.roleName       = name;
            this.description    = desc;
            this.bIsMale        = b;
        }
    }

    public class RequestChatListMsg : MessageBase<List<RoleInfo>>
    {
        public RequestChatListMsg()
        {
        }
    }

    public enum RecordState
    {
        StartRecord,
        StopRecord
    }

    public class RecordRequestedMsg : MessageBase
    {
        public RecordState recordState;
        public RecordRequestedMsg(RecordState recordState)
        {
            this.recordState = recordState;
        }
    }

    public class ConversationConnectCompleteMsg : MessageBase
    {
        public string userName;
        public int dailyQuota;
        public int dailyLimit;
        public bool bAIFirst;
        public float speakDuration;

        public ConversationConnectCompleteMsg(ConversationInfo conversationInfo)
        {
            this.userName       = conversationInfo.userName;
            this.dailyQuota     = conversationInfo.usedQuota??0;
            this.dailyLimit     = conversationInfo.dailyLimit??100;
            this.bAIFirst       = conversationInfo.bAIFirst??false;
            this.speakDuration  = conversationInfo.speakDuration;
        }
    }

    public class ConversationConnectErrorMsg : MessageBase
    {
        public string errorStr;
        public ConversationConnectErrorMsg(string errorStr)
        {
            this.errorStr = errorStr;
        }
    }

    public class PlayAISpeechMsg : MessageBase
    {
        public Action finishAction;

        public PlayAISpeechMsg(Action finishAction)
        {
            this.finishAction = finishAction;
        }
    }

    public class StopAISpeechMsg : MessageBase
    {
        public StopAISpeechMsg()
        {
        }
    }    
}