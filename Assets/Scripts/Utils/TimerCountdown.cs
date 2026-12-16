using System;
using UnityEngine;

namespace MetroPlatform
{
    [Serializable]
    public class TimerCountdown
    {
        public bool Debugging = false;
        public string Name = "DefaultName";

        [SerializeField] private float _timeTotal; // счётчик времени
        [SerializeField] private float _timeCounter; // сколько осталось времени

        [field: SerializeField] public bool IsRunning { get; private set; }
        public bool IsFinished => _timeCounter <= 0f;
        public float Progress => 1f - (_timeCounter / _timeTotal);
        public float ProgressReversed => _timeCounter / _timeTotal;

        public event Action TimerStart = delegate { };
        public event Action TimerStop = delegate { };

        public TimerCountdown(float timeTotal, string name = "")
        {
            _timeTotal = timeTotal;
            Name = name;
        }

        public void Start(float newTimeTotal)
        {
            _timeTotal = newTimeTotal;
            Start();
        }

        public void Start()
        {
            if (Debugging)
            {
                // таймер с таким-то именем стартовал, с каким он стартовал
                Debug.Log($"Timer {Name} Start. TimeTotal: {_timeTotal}");
            }

            _timeCounter = _timeTotal;
            // если таймер не идёт, то мы его запускаем
            if (!IsRunning)
            {
                IsRunning = true;
                TimerStart.Invoke();
            }
        }

        public void Stop()
        {
            if (Debugging)
            {
                Debug.Log($"Timer {Name} Stop. TimeTotal: {_timeTotal}");
            }

            // если таймер идёт, то мы его останавливаем
            if (IsRunning)
            {
                IsRunning = false;
                TimerStop.Invoke();
            }
        }

        // цикл обновления таймера
        public void Tick(float deltaTime)
        {
            if (IsRunning && _timeCounter > 0f)
            {
                _timeCounter -= deltaTime;
            }

            if (IsRunning && _timeCounter < 0f)
            {
                Stop();
            }
        }

        // заного запускаем таймер
        public void Reset()
        {
            _timeCounter = _timeTotal;
        }

        public void Pause()
        {
            IsRunning = false;
        }

        public void Resume()
        {
            IsRunning = true;
        }

        public void SwitchTimerOnOff()
        {
            IsRunning = !IsRunning;
        }
    }
}
