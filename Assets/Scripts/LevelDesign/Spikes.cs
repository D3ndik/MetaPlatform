using UnityEngine;

namespace MetroPlatform
{
    public class Spikes : DebuggableMonoBehaviour
    {
        [SerializeField] private float _damage = 10f;

        private void Start()
        {
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (Debugging)
                Debug.Log("Spikes OnTriggerEnter2D");

            var damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                if (Debugging)
                    Debug.Log($"Spikes damageable: {damageable.GetType().ToString()}");
                damageable.ReceiveDamage(_damage);
            }
        }
    }
}
