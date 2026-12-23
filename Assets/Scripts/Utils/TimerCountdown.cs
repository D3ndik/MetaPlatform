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
        public bool IsFinished => _timeCounter <= 0f; // закончилось время
        public float Progress => 1f - (_timeCounter / _timeTotal);//доля прошедшего времени
        public float ProgressReversed => _timeCounter / _timeTotal;//доля оставшегося
        //события запувка и остановки таймера
        public event Action TimerStart = delegate { };
        public event Action TimerStop = delegate { };

        public TimerCountdown(float timeTotal, string name = "")//Конструктор — специальный член класса,
        // вызываемый при создании его экземпляра и предназначенный для первоначальной инициализации объекта 
        {
            _timeTotal = timeTotal;//длительность
            Name = name;//имя
        }

        public void Start(float newTimeTotal)//Перегрузка методов — возможность объявить
        // несколько методов с одинаковым именем, но разными списками параметров в одном классе.
        {
            _timeTotal = newTimeTotal;//заменяем длительность
            Start();//вызываем 2 старт без параметров
        }
        //включаем таймер и сообщаем подписчикам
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
                IsRunning = true;//включаем
                TimerStart.Invoke();//сообщаем подписчикам
            }
        }
        //остановка таймера и уведомление об этом подписчиков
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
            if (IsRunning && _timeCounter > 0f)//запущен ли таймер и осталось ли время
            {
                _timeCounter -= deltaTime;//время - длительность прошедшего кадра
            }

            if (IsRunning && _timeCounter < 0f)//если работает и время отриц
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
