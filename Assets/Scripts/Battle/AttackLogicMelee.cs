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

        private void OnValidate()
        {
            AnimAttackParamHash = Animator.StringToHash(AnimAttackName);
        }

        public void Attack(Collider2D collider, ContactFilter2D contactFilter, float distance)
        {
            Vector2 castDir = collider.transform.TransformDirection(Vector2.right);
            var raycastHits = new List<RaycastHit2D>();
            collider.Cast(castDir, contactFilter, raycastHits, distance);

            foreach (var hit in raycastHits)
            {
                CondDebugLog($"PlayerAttack.Attack hit: {hit.transform.name}");
                if (hit.transform.TryGetComponent<IDamageable>(out var dmgTarget))
                    dmgTarget.ReceiveDamage(Damage);
            }
        }
    }
}
