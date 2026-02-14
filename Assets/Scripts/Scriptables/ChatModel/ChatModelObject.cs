using UnityEngine;

namespace Granden.ElderCareAI
{
    [CreateAssetMenu(fileName = "ChatModelObject", menuName = "Scriptable Objects/ChatModelObject")]
    public class ChatModelObject : ScriptableObject
    {
        public string modelId;
        public Sprite icon;
        public GameObject modelPrefab;
    }
}
