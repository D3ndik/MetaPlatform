using UnityEngine;
using UnityEngine.Events;

namespace MetroPlatform
{
    public class Sensor : DebuggableMonoBehaviour
    {
        [SerializeField] private Collider2D _collider;
        [SerializeField] private UnityEvent _activated;

        private void Start()
        {
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (Debugging)
                Debug.Log("Sensor OnTriggerEnter2D");

            var damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                if (Debugging)
                    Debug.Log($"Sensor damageable: {damageable.GetType().ToString()}");
                _activated.Invoke();
            }
        }
    }
}
