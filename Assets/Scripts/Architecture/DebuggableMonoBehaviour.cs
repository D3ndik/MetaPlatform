using UnityEngine;

namespace MetroPlatform
{
    public class DebuggableMonoBehaviour : MonoBehaviour
    {
        [SerializeField] protected bool Debugging;//позволяет включать выключать отладку через инспектор

        protected void CondDebugLog(string debugMessage)//Защищённый метод, принимающий строку с отладочным сообщением и ничего не возвращающий
        {
            if (Debugging)
                Debug.Log(debugMessage);//Если отладка включена, выводим сообщение в консоль
        }
    }
}
