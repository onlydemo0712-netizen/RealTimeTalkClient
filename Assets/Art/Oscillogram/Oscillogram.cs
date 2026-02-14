using UnityEngine;
using UnityEngine.Events;

namespace Granden.cgmr
{
    public class Oscillogram : MonoBehaviour
    {
        [SerializeField] new ParticleSystem particleSystem;
        [SerializeField] new Rigidbody rigidbody;
        [SerializeField] [Min(0)] [Tooltip("每分钟跳动次数")] public int frequency;
        [SerializeField] [Tooltip("跳动时施加的力")] public float amplitude;
        [SerializeField] UnityEvent beatEvent;

        float lastTime;

        void FixedUpdate()
        {
            particleSystem.Emit(1);
            particleSystem.Simulate(Time.fixedDeltaTime, true, false);

            if (Time.fixedTime - lastTime > 60.0f / frequency)
            {
                beatEvent.Invoke();
                rigidbody.AddForce(Vector3.up * amplitude);
                lastTime = Time.fixedTime;
            }
        }
    }
}