using System.Collections;
using UnityEngine;

namespace MetroPlatform
{
    public class SelfDestruction : MonoBehaviour
    {
        [SerializeField] private float _lifeTime = 0.25f;

        private void Start()
        {//Корутина — механизм Unity, позволяющий приостанавливать выполнение метода и продолжать его спустя определённое время или при выполнении условия
            StartCoroutine(DestroyItself(_lifeTime));
        }

        private IEnumerator DestroyItself(float lifeTime)
        {
            yield return new WaitForSeconds(lifeTime);//ждём 
            Destroy(gameObject);
        }
    }
}
