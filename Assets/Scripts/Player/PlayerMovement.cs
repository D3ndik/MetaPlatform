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
        [SerializeField] private float _inputBufferJumpTotal = 0.15f;
        [SerializeField] private float _inputBufferJumpCounter;

        [SerializeField] private float _coyoteTimeTotal = 0.1f; // дополнительное время прыжка
        [SerializeField] private float _coyoteTimeCounter;

        // Serializing for debug purposes
        [Header("Inner Working")]
        [SerializeField] private float _moveHorizontal;
        // прыжок
        [SerializeField]private bool _canJump;
        [SerializeField]private bool _grounded;
        [SerializeField]private Collider2D _groundHit;
        [SerializeField] private float _moveVertical;
        [SerializeField] private bool _jumping;
        [SerializeField] private float _jumpCounter;

        private float _inputAxisX => _playerInput.InputAxisX;
        private bool _inputJump => _playerInput.InputJump;

        [Header("Refs")]
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private Collider2D _groundCheckColl;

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
            // Input
            InputBufferJump(_inputJump);
            OnJump(_inputBufferJumpCounter > 0);

            _canJump = CanJump();
            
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

        private void InputBufferJump(bool inputJump)
        
        {
            if (inputJump)
            
            {
                _inputBufferJumpCounter = _inputBufferJumpTotal;
            }
            else if (_inputBufferJumpCounter > 0)
            
            {
                _inputBufferJumpCounter -= Time.deltaTime;
            }
        }

        
        private bool CanJump()
        {
            _grounded = Grounded();

            if (_grounded)
            
            {
                _coyoteTimeCounter = _coyoteTimeTotal;
            }
            else if (_coyoteTimeCounter > 0)
            
            {
                _coyoteTimeCounter -= Time.deltaTime;
            }

            return  _coyoteTimeCounter > 0;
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
            //RaycastHit2D raycastHit = Physics2D.Raycast(_groundCheckT.position, Vector2.down, 0.05f, _jumpLayerMask);

            RaycastHit2D raycastHit = Physics2D.BoxCast(_groundCheckColl.bounds.center, _groundCheckColl.bounds.size, 0f, Vector2.down, 0.1f, _jumpLayerMask);
            _groundHit = raycastHit.collider;

            Debug.DrawRay(_groundCheckColl.bounds.center + new Vector3(-_groundCheckColl.bounds.extents.x, 0), 
            Vector2.down * (_groundCheckColl.bounds.extents.y + 0.1f), Color.cyan);

            // если не равен null то произошло попадание
            return raycastHit.collider != null;
        }
    }
}
