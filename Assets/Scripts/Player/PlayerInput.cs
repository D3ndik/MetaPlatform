using UnityEngine;

namespace MetroPlatform
{
    public class PlayerInput : MonoBehaviour
    {
        public float InputAxisX;
        public bool InputJump;
        public bool InputAttack;

        private void Start()
        {
        
        }
        // вызываем каждый кадр и считываем ввод
        private void Update()
        {
            InputAxisX = Input.GetAxisRaw("Horizontal");//считываение горизонтальной оси без сглаживания -1 0 1 
            InputJump = Input.GetButtonDown("Jump");//проверка нажатия прыжка
            InputAttack = Input.GetMouseButtonDown(0);//проверка нажатия лкм
        }
    }
}
