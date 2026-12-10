using UnityEngine;

namespace MetroPlatform
{
    public class PlayerInput : MonoBehaviour
    {
        public float InputAxisX;

        private void Start()
        {
        
        }

        private void Update()
        {
            InputAxisX = Input.GetAxisRaw("Horizontal");
        }
    }
}
