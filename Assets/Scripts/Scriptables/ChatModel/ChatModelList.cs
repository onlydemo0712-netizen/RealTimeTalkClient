using System.Collections.Generic;
using UnityEngine;

namespace Granden.ElderCareAI
{
    [CreateAssetMenu(fileName = "ChatModelList", menuName = "Scriptable Objects/ChatModelList")]
    public class ChatModelList : ScriptableObject
    {
        public List<ChatModelObject> modelList;
    }
}
