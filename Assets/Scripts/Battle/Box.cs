using UnityEngine;

namespace MetroPlatform
{
    public class Box : MonoBehaviour, IDamageable
    {
        public void ReceiveDamage(float damage)
        {
            Destroy(gameObject);
        }
    }
}
