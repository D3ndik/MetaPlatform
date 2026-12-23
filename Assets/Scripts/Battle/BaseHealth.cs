using UnityEngine;
using UnityEngine.Events;

namespace MetroPlatform
{
    public class BaseHealth : DebuggableMonoBehaviour, IDamageable//BaseHealth реализует интерфейс IDamageable
    {
        [SerializeField] private HealthBank _currentHealth;//текущее
        [SerializeField] private HealthStats _healthStats;//макс

        public UnityEvent OnDie;//событие вызываемое при смерти объекта
        //нормализованное хп = текущее/макс
        public float HealthNorm => _currentHealth.HitPoints / _healthStats.MaxHealth.HitPoints;

        private void Start()
        {
            _currentHealth.HitPoints = _healthStats.MaxHealth.HitPoints;
        }
        //метод получения урона
        public void ReceiveDamage(float damage)// метод реализующий контракт с интерейсом IDamageable
        {
            if (Debugging)
                Debug.Log($"BaseHealth ReceiveDamage damage {damage}", this);

            _currentHealth.HitPoints -= damage;

            if (_currentHealth.HitPoints <= 0f)
            {
                if (Debugging)
                    Debug.Log("BaseHealth ReceiveDamage dying", this);
                OnDie.Invoke();
                Destroy(gameObject);
            }
        }
    }
}
