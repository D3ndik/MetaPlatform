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
        [SerializeField] private Transform _visuals;
        [SerializeField] private Animator _animator;

        private static readonly int AnimVelocityX = Animator.StringToHash("VelocityX");
        private static readonly int AnimJumping = Animator.StringToHash("Jumping");

        private void Awake()
        {
            if (_rigidbody == null)
                _rigidbody = GetComponent<Rigidbody2D>();
            if (_playerInput == null)
                _playerInput = GetComponent<PlayerInput>();
            if (_animator == null)
                _animator = _visuals.GetComponent<Animator>();
        }

        // Update is called once per frame
        private void Update()
        {
            // Input
            InputBufferJump(_inputJump);
            OnJump(_inputBufferJumpCounter > 0);

            _canJump = CanJump();

            // время прыжка 
            if (_jumping)
            {
                _jumpCounter -= Time.deltaTime;
                if (_jumpCounter <= 0)
                {
                    _jumping = false;
                }
            }

            Animate();
            Flip(_inputAxisX);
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

        // Visuals
        private void Animate()
        {
            _animator.SetFloat(AnimVelocityX, Mathf.Abs(_inputAxisX));
            _animator.SetBool(AnimJumping, !_grounded);// пока в воздухе проигрывается анимация прыжка
        }

        private void Flip(float inputAxisX)
        {
            // если бежит на право то мы не поворачиваем персонажа
            if (inputAxisX >= 0f)
                transform.localEulerAngles = Vector3.zero;
            else
                // иначе поворачиваем его на 180, т.е. на лево
                transform.localEulerAngles = new Vector3(0f, -180f, 0f);
        }

        /// <summary>
        /// ходьба и бег
        /// </summary>
        /// <param name="InputAxisX"></param>
        private float FixedMove(float InputAxisX) //горизонтальное движение
        {
            return InputAxisX * _walkSpeed;
        }

            private float FixedJump(bool jumping) //вертикальное движение/прыжок
        {
            if (jumping)
            {
                return _jumpForce;
            }
            // возвращаем значение по умолчанию или если не было jumping
            return 0f;
        }
        
        private void InputBufferJump(bool inputJump) //буфферизация прыжка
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

        
        private bool CanJump() //проверка возможности прыжка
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

        //Events
        private void OnJump(bool inputJump) //запуск прыжка
        {
            if (inputJump && _canJump)
            {
                _jumping = true;
                _jumpCounter = _jumpTimeTotal;
            }
        }

        //Checks
        private bool Grounded() //проверка поверхности под персонажем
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
