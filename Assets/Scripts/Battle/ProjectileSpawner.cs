using UnityEngine;

namespace MetroPlatform
{
    public class ProjectileSpawner : DebuggableMonoBehaviour
    {
        [SerializeField] private GameObject _projPrefab;
        [SerializeField] private float _projSpeed = 6.0f;
        [SerializeField] private Vector3 _projDirection = Vector3.right;
        [SerializeField] private Transform _attackT;
        [SerializeField] private Collider2D _collider;

        private void Awake()
        {
            if (_attackT == null)//Проверяем, назначена ли ссылка на точку появления снаряда
                _attackT = GetComponent<Transform>();//Получаем компонент Transform текущего игрового объекта и сохраняем ссылку на него
        }
        //Атрибут, добавляющий команду Spawn в контекстное меню компонента в Inspector. 
        //Используется для ручного вызова метода, например при тестировании
        [ContextMenu("Spawn")]
        public void Spawn()
        {   //создаём экземпляр объекта снаряда
            var spawnedGo = Instantiate(_projPrefab, _attackT.position, Quaternion.identity);
            //Проверяем наличие компонента Projectile на созданном объекте
            if (spawnedGo.TryGetComponent<Projectile>(out Projectile projectile))
                //Инициализируем снаряд, передавая ему скорость, направление движения и коллайдер источника выстрела
                projectile.Initialize(_projSpeed, _projDirection, _collider);
        }
    }
}
