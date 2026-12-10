using System.Runtime.Serialization;
using UnityEngine;

namespace MetroPlatform
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [field: SerializeField] private float _walkSpeed = 6f;

        // Serializing for debug purposes
        [Header("Inner Working")]
        [field: SerializeField] private float _inputAxisX => _playerInput.InputAxisX;

        [SerializeField] private float _moveHorizontal;

        [Header("Refs")]
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Rigidbody2D _rigidbody;

        private void Awake()
        {
            if (_rigidbody == null)
                _rigidbody = GetComponent<Rigidbody2D>();
            if (_playerInput == null)
                _playerInput = GetComponent<PlayerInput>();
        }

        // Update is called once per frame
        private void Update()
        {

        }

        private void FixedUpdate()
        {
            // Walk & run
            _moveHorizontal = FixedMove(_inputAxisX);

            //Jump

            //Finally uisng forces
            _rigidbody.linearVelocity = new Vector2(_moveHorizontal, 0f); //Vector2.right;
        }
        
        /// <summary>
        /// Walk & run
        /// </summary>
        /// <param name="InputAxisX"></param>
        private float FixedMove(float InputAxisX)
        {
            return InputAxisX * _walkSpeed;
        }
    }
}
