using CrazyMinnow.SALSA;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

using XPlan;
using XPlan.OpenAI;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class ChatRoleProvider : NotifyMonoBehaviour
    {
        [SerializeField] private GameObject modelAnchor;
        [SerializeField] private RealTimeAudioPlayer player;
        [SerializeField] private AudioSource audioSource;

        private GameObject modelGO;
        private string currId = string.Empty;


        /**********************
         * Notify 觸發
         * ********************/
        [NotifyHandler]
        public void GenerateChatRole(CreateChatRoleMsg msg)
        {
            if (!this || !gameObject) 
                return; // 保險：避免被卸載中的物件還收到通知

            if (!modelAnchor)
            {
                Debug.LogWarning(
                    $"[ChatRoleProvider] 收到 CreateChatRoleMsg 但 modelAnchor 已失效/為空。scene={gameObject.scene.name} active={gameObject.activeInHierarchy}",
                    this
                );
                return;
            }

            if (currId == msg.roleInfo.id)
            {
                return;
            }

            if (modelGO != null)
            {
                GameObject.DestroyImmediate(modelGO);
            }

            currId  = msg.roleInfo.id;
            modelGO = CreateRole(msg.modelPrefab);

            // 脣形
            Salsa salsa                 = modelGO.GetComponentInChildren<Salsa>();
            salsa.audioSrc              = audioSource;
            salsa.useExternalAnalysis   = true;
            salsa.needAudioSource       = false;    // 才不會在 AnalyzeAudio 那邊卡 audioSrc.clip == null
            salsa.scaleExternalAnalysis = true;     // 正規化處理
            salsa.getExternalAnalysis   = GetExternalAnalysis;

            // 情緒
            AnimController anim         = modelGO.AddOrFindComponent<AnimController>(); // 加掛動作管理器
            anim.SetEmotion(msg.roleInfo.motion);
        }

        /**********************
         * 其他
         * ********************/
        private GameObject CreateRole(GameObject modelPrefab)
        {
            if (modelAnchor == null || modelPrefab == null)
                return null;

            return GameObject.Instantiate(modelPrefab, modelAnchor.transform);
        }

        private float GetExternalAnalysis()
        {
            if (!player.TryGetLatestFrame(out var frame, out var ch))
                return 0f;

            // 簡單算平均絕對值當能量
            double sum  = 0;
            int len     = frame.Length;

            for (int i = 0; i < len; i += ch)
            {
                sum += Mathf.Abs(frame[i]); // 只抓第一聲道
            }

            float energy = (float)(sum / (len / ch));
            // 視需求 clamp 到 0~1
            return Mathf.Clamp01(energy * 3f); // 乘一點 gain
        }
    }
}
