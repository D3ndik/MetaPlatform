using UnityEngine;

namespace MetroPlatform
{
    public class Projectile : DebuggableMonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _damage = 6.0f;
        [SerializeField] private float _speed = 6.0f;
        [SerializeField] private Vector3 _direction = Vector3.right;

        [Header("Refs")]
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private Collider2D _colliderProj;
        [SerializeField] private SelfDestruction _selfDestruction;
        //находим коллайдер снаряда
        private void Awake()
        {
            if (_colliderProj == null)
                _colliderProj = GetComponent<Collider2D>();
        }
        //двигаем его
        private void FixedUpdate()
        {
            _rigidbody.linearVelocity = _direction * _speed;//направление и скорость
        }
        //настройка снаряда после создания
        public void Initialize(float speed, Vector3 direction, Collider2D colliderSpawner = null)
        {
            _speed = speed;//скорость 
            _direction = direction;//направление
            //Если снаряд летит вправо, обнуляем поворот. Если влево — разворачиваем на 180 градусов вокруг оси Y
            if (direction.x > 0)
                transform.localEulerAngles = Vector3.zero;
            else if (direction.x < 0)
                transform.localEulerAngles = new Vector3(0, -180, 0);
            //При положительном направлении по Y обнуляем поворот, при отрицательном — поворачиваем вокруг оси X на 180 градусов
            if (direction.y > 0)
                transform.localEulerAngles = Vector3.zero;
            else if (direction.y < 0)
                transform.localEulerAngles = new Vector3(180, 0, 0);
            //Если коллайдер источника передан, отключаем взаимодействие между коллайдером снаряда и коллайдером источника
            if (colliderSpawner != null)
                Physics2D.IgnoreCollision(colliderSpawner, _colliderProj);
        }
        //вызывается при начале пересечения коллайдеров, когда один из них является триггером
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (Debugging)
                Debug.Log("Projectile OnTriggerEnter2D");

            _speed = 0f;
            _selfDestruction.enabled = true;//Включаем компонент самоуничтожения
            var damageable = other.GetComponent<IDamageable>();//Ищем на объекте компонент, реализующий интерфейс получения урона
            if (damageable != null)//Проверяем, способен ли объект получать урон
            {
                if (Debugging)
                    Debug.Log($"Projectile damageable: {damageable.GetType().ToString()}");
                damageable.ReceiveDamage(_damage);//Передаём объекту величину урона снаряда
            }
        }
    }
}

