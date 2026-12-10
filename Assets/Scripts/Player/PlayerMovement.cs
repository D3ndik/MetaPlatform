using System.Runtime.Serialization;
using UnityEngine;

namespace MetroPlatform
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _walkSpeed = 6f;

        [Header("Jump Settings")]
        [SerializeField] private float _jumpForce = 9f;
        [SerializeField] private LayerMask _jumpLayerMask;
        [SerializeField] private float _jumpTimeTotal = 0.15f;

        // Serializing for debug purposes
        [Header("Inner Working")]
        [SerializeField] private float _moveHorizontal;
        // прыжок
        private bool _canJump => Grounded();
        [SerializeField] private float _moveVertical;
        [SerializeField] private bool _jumping;
        [SerializeField] private float _jumpCounter;

        private float _inputAxisX => _playerInput.InputAxisX;
        private bool _inputJump => _playerInput.InputJump;

        [Header("Refs")]
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private Transform _groundCheckT;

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
            OnJump(_inputJump);

            // время прыжка 
            if(_jumping)
            {
                _jumpCounter -= Time.deltaTime;
                if (_jumpCounter <= 0)
                {
                    _jumping = false;
                }
            }
        }

        private void FixedUpdate()
        {
            // ходьба и бег
            _moveHorizontal = FixedMove(_inputAxisX);

            //прыжок
            _moveVertical = FixedJump(_jumping);

            //Finally uisng forces
            _rigidbody.linearVelocity = new Vector2(_moveHorizontal, _moveVertical); //Vector2.right;
        }
        
        /// <summary>
        /// ходьба и бег
        /// </summary>
        /// <param name="InputAxisX"></param>
        private float FixedMove(float InputAxisX)
        {
            return InputAxisX * _walkSpeed;
        }

        private float FixedJump(bool jumping)
        {
            if (jumping)
            {
                return _jumpForce;
            }
            // возвращаем значение по умолчанию или если не было jumping
            return 0f;
        }

        //Events
        private void OnJump(bool inputJump)
        {
            if (inputJump && _canJump)
            {
                _jumping = true;
                _jumpCounter = _jumpTimeTotal;
            }
        }

        //Checks
        private bool Grounded()
        {
            RaycastHit2D raycastHit = Physics2D.Raycast(_groundCheckT.position,
                Vector2.down, 0.05f, _jumpLayerMask);

            Debug.DrawRay(_groundCheckT.position, Vector2.down, Color.cyan, 2f);

            // если не равен null то произошло попадание
            return raycastHit.collider != null;
        }
    }
}
