using System.Collections.Generic;
using UnityEngine;

namespace MetroPlatform
{
    [CreateAssetMenu(fileName = "AttackLogicMelee new", menuName = "Scriptable Objects/AttackLogicMelee")]
    public class AttackLogicMelee : DebuggableScriptableObject
    {
        [SerializeField] public float Damage = 5f;
        [HideInInspector] public int AnimAttackParamHash;
        [SerializeField] protected string AnimAttackName;
        //превращает имя параметра аниматора в число
        private void OnValidate()
        {
            AnimAttackParamHash = Animator.StringToHash(AnimAttackName);//строка с именем параметра анимации,
            //статический метод, преобразующий смтроку в целочисл идентификатор, то где хранится хеш
        }
        //метод ищет, что попадает в зону атаки и наносит урон всему, что может его получить
        public void Attack(Collider2D collider, ContactFilter2D contactFilter, float distance)
        {
            Vector2 castDir = collider.transform.TransformDirection(Vector2.right);
            var raycastHits = new List<RaycastHit2D>();//сюда записываются попадания
            collider.Cast(castDir, contactFilter, raycastHits, distance);//мысленно проталкивает форму коллайдера в направлении castDir
            //на distance и записывае твсё что задевает. сам объект при этом не двигается

            foreach (var hit in raycastHits)//перебиравем попадания
            {
                CondDebugLog($"PlayerAttack.Attack hit: {hit.transform.name}");
                if (hit.transform.TryGetComponent<IDamageable>(out var dmgTarget))
                    dmgTarget.ReceiveDamage(Damage);
            }
        }
    }
}
