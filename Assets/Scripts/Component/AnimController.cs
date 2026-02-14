using System.Collections;
using CrazyMinnow.SALSA;
using UnityEngine;

using XPlan;

namespace Granden.ElderCareAI
{
    public class AnimController : MonoBehaviour
    {
        private Salsa salsa;
        private Animator animator;
        private Emoter emotionController;

        private const string Idle               = "Idle";
        private const string Talking            = "Talking";
        private readonly string[] RandList      = { "Loiter0", "Loiter1", "Loiter2", "Think" };

        private Coroutine idleCoroutne  = null; 

        private void Awake()
        {
            salsa               = GetComponentInChildren<Salsa>();
            animator            = GetComponentInChildren<Animator>();
            emotionController   = GetComponentInChildren<Emoter>();

            if (salsa == null || animator == null || emotionController == null)
            {
                LogSystem.Record("AnimController 無法取得 Salsa 或 Animator", LogType.Error);
            }
        }

        private void Start()
        {
            animator.SetTrigger(Idle);

            StartNewIdleCalculate();
        }

        /* =====================================
         * 外部
         * =====================================*/
        public void SetEmotion(string emotionKey)
        {
            emotionController.ManualEmote(emotionKey, ExpressionComponent.ExpressionHandler.OneWay);
        }

        /* =====================================
         * 內部
         * =====================================*/
        private void StartNewIdleCalculate()
        {
            if (idleCoroutne != null)
            {
                StopCoroutine(idleCoroutne);
                idleCoroutne = null;
            }

            idleCoroutne = StartCoroutine(CalculateIdleTime());
        }

        private IEnumerator CalculateIdleTime()
        {
            while(true)
            {
                float waitTime = Random.Range(5f, 10f);
                yield return new WaitForSeconds(waitTime);
                // 隨機一個動作
                animator.SetTrigger(RandList[Random.Range(0, RandList.Length)]);
            }
        }

        private void OnEnable()
        {
            Salsa.StartedSalsaing += OnStartedSalsaing;
            Salsa.StoppedSalsaing += OnStopedSalsaing;
        }

        private void OnDisable()
        {
            Salsa.StartedSalsaing -= OnStartedSalsaing;
            Salsa.StoppedSalsaing -= OnStopedSalsaing;
        }

        private void OnStartedSalsaing(object sender, Salsa.SalsaNotificationArgs args)
        {
            if (args.salsaInstance != salsa) return;
            animator.SetTrigger(Talking);

            if (idleCoroutne != null)
            {
                StopCoroutine(idleCoroutne);
                idleCoroutne = null;
            }
        }

        private void OnStopedSalsaing(object sender, Salsa.SalsaNotificationArgs args)
        {
            if (args.salsaInstance != salsa) return;
            
            animator.SetTrigger(Idle);
            StartNewIdleCalculate();    
        }
    }
}
