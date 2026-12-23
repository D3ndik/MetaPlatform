using System.Collections.Generic;
using UnityEngine;

namespace MetroPlatform
{
    public class PlayerMovement : DebuggableMonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _walkSpeed = 6f;

        [Header("Jump Settings")]
        [SerializeField] private float _jumpForce = 9f;
        [SerializeField] private float _jumpTimeTotal = 0.15f;
        [SerializeField] private LayerMask _jumpLayerMask;

        //Fall
        [SerializeField] private float _jumpFallAcceleration = 0.3f;

        //Input Buffer
        [SerializeField] private float _inputBufferJumpTotal = 0.15f;
        [SerializeField] private float _inputBufferJumpCounter;

        //CoyoteTime
        [SerializeField] private float _coyoteTimeTotal = 0.1f; // дополнительное время прыжка

        // Serializing for debug purposes
        [Header("Inner Working")]
        [SerializeField] private float _moveHorizontal;

        // прыжок
        [SerializeField] private float _jumpFallForceActing;
        [SerializeField]private bool _canJump;
        [SerializeField]private bool _grounded;
        [SerializeField]private Collider2D _groundHit;
        [SerializeField] private float _moveVertical;

        private float _inputAxisX => _playerInput.InputAxisX;
        private bool _inputJump => _playerInput.InputJump;
    
        // Timers
        [SerializeField] private TimerCountdown _timerJump;
        [SerializeField] private TimerCountdown _timerFall;
        [SerializeField] private TimerCountdown _timerCoyoteTime;
        [SerializeField] private List<TimerCountdown> _timers; // лист таймеров

        [Header("Refs")]
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private Collider2D _groundCheckColl;
        [SerializeField] private Transform _visuals;
        [SerializeField] private Animator _animator;

        private static readonly int AnimVelocityX = Animator.StringToHash("VelocityX");
        private static readonly int AnimJumping = Animator.StringToHash("Jumping");
        private static readonly int AnimFalling = Animator.StringToHash("Falling");

        private void Awake()
        {
            if (_rigidbody == null)
                _rigidbody = GetComponent<Rigidbody2D>();
            if (_playerInput == null)
                _playerInput = GetComponent<PlayerInput>();
            if (_animator == null)
                _animator = _visuals.GetComponent<Animator>();

            InitializeTimers();
        }

        private void InitializeTimers()
        {
            _timerJump = new TimerCountdown(_jumpTimeTotal, "_timerJump"); //создаём экземпляр класса TimerCountdown и передаём ему длительность и имя
            if (Debugging)
                _timerJump.Debugging = true;
            _timerFall = new TimerCountdown(999f, "_timerFall");//таймер падения на 999сек, пока не остановим
            _timerCoyoteTime = new TimerCountdown(_coyoteTimeTotal, "_timerCoyoteTime");// таймер на прыжок после схода с платформы

            //Events
            _timerJump.TimerStart += () => _animator.SetBool(AnimJumping, _timerJump.IsRunning);//подписка на событие для включения аним прыжка
            //падение
            _timerJump.TimerStop += () =>
            {
                _timerFall.Start();
                _animator.SetBool(AnimJumping, _timerJump.IsRunning);//остановка аним прыжка
                _animator.SetBool(AnimFalling, _timerFall.IsRunning);//включение аним падения
            };
            _timerFall.TimerStart += () => _jumpFallForceActing = 0f;//обнуляем скорость падения
            _timerFall.TimerStop += () => _animator.SetBool(AnimFalling, _timerFall.IsRunning);//останавливаем падение

            _timers = new List<TimerCountdown>(3) { _timerJump, _timerFall, _timerCoyoteTime };//лист из таймеров
        }

        // Update is called once per frame
        private void Update()
        {
            // Input
            InputBufferJump(_inputJump);//временное сохранение нажатия прыжка
            OnJump(_inputBufferJumpCounter > 0);//true если вермя нажатия прыжка ещё не истекло, иначен запускаем прыжок

            _canJump = CanJump();// проверка на то можем ли прыгнуть

            //Timers (updated every frame)
            UpdateTimers();//обновляем все запущенные таймеры

            //Visuals
            Animate();//установка параметра горизонтального движения в аниматоре
            Flip(_inputAxisX);//разворот персонажа в зависимости от направления ввода
        }

        private void UpdateTimers()
        {
            foreach (var timer in _timers)// для каждого таймера
            {
                if (timer.IsRunning)
                {
                    CondDebugLog($"Timer {timer.Name} is Running");
                    timer.Tick(Time.deltaTime);// вычитаем время прошедшего кадра
                }
            }
        }

        private void FixedUpdate()//через опр вермя
        {
            // ходьба и бег
            _moveHorizontal = FixedMove(_inputAxisX);

            //Jump
            if (_timerJump.IsRunning)
            {
                _moveVertical = FixedJump();
                CondDebugLog($"_moveVertical {_moveVertical}");
            }
            //Fall
            else if (_timerFall.IsRunning)
            {
                _moveVertical = FixedFall();
                CondDebugLog($"_moveVertical {_moveVertical}");
            }

            //Проверяем, нужно ли изменить состояние персонажа
            ChangeTimersState();

            //Finally uisng forces
            _rigidbody.linearVelocity = new Vector2(_moveHorizontal, _moveVertical); //Vector2.right;
        }

        // Visuals
        private void Animate()
        {
            _animator.SetFloat(AnimVelocityX, Mathf.Abs(_inputAxisX));//передаём модуль значения ввода в аниматор
        }

        private void Flip(float inputAxisX)
        {
            if (inputAxisX == 0f)
                return;

            if (inputAxisX > 0f)
                transform.localEulerAngles = Vector3.zero;
            else
                transform.localEulerAngles = new Vector3(0f, -180f, 0f);// поворот по y на -180 градусов
        }

        /// <summary>
        /// ходьба и бег
        /// </summary>
        /// <param name="InputAxisX"></param>
        private float FixedMove(float InputAxisX) //горизонтальное движение
        {
            return InputAxisX * _walkSpeed;
        }

        private void ChangeTimersState()
        {   
            //Stop
            if (_timerFall.IsRunning && _grounded)
                _timerFall.Stop();
            //Stop jumping if grounded
            if (_timerJump.IsRunning && _grounded && _timerJump.Progress > 0.3f)
                _timerJump.Stop();
        }

        private float FixedJump()
        {
            return _jumpForce * _timerJump.ProgressReversed;//вертикальное ослабление
        }

        private float FixedFall()
        {
            //-=ускорение падения
            _jumpFallForceActing -= _jumpFallAcceleration;
            return _jumpFallForceActing;
        }
        
        private void InputBufferJump(bool inputJump) //временное хранение нажатия прыжка
        {
            if (inputJump)
            {
                _inputBufferJumpCounter = _inputBufferJumpTotal;// запуск таймера на 0.15сек
            }
            else if (_inputBufferJumpCounter > 0)//если время идёт
            {
                _inputBufferJumpCounter -= Time.deltaTime;
            }
        }
        
        private bool CanJump() //проверка возможности прыжка
        {
            _grounded = Grounded();

            if (_grounded)
            {
                _timerCoyoteTime.Reset();
                _timerCoyoteTime.Start();
            }

            return _timerCoyoteTime.IsRunning && !_timerJump.IsRunning;
        }

        //Events
        private void OnJump(bool inputJump) //запуск прыжка
        {
            if (inputJump && _canJump && !_timerJump.IsRunning)
                _timerJump.Start(_jumpTimeTotal);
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
