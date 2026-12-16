using System.Collections.Generic;
using UnityEngine;

namespace MetroPlatform
{
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private float _distance = 0.5f;
        [SerializeField] private ContactFilter2D _contactFilter = new ContactFilter2D();

        [Header("Refs")]
        [SerializeField] private Collider2D _collider;
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Animator _animator;

        private bool _inputAttack => _playerInput.InputAttack;

        private static readonly int AnimAttack = Animator.StringToHash("AttackPunch");

        private void Awake()
        {
            if (_playerInput == null)
                _playerInput = GetComponentInParent<PlayerInput>();
        }

        private void Update()
        {
            if (_inputAttack)
            {
                _animator.SetTrigger(AnimAttack);

                Vector2 castDir = transform.TransformDirection(Vector2.right);
                var raycastHits = new List<RaycastHit2D>();
                _collider.Cast(castDir, _contactFilter, raycastHits, _distance);

                foreach (var hit in raycastHits)
                {
                    Debug.Log("");
                }
            }
        }
    }
}
