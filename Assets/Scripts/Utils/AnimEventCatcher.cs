using UnityEngine;

namespace MetroPlatform
{
    public class AnimEventCatcher : MonoBehaviour
    {
        [SerializeField] private PlayerAttack _playerAttack;

        public void AnimEvent()
        {
            _playerAttack.Attack();
        }

        public void AnimFinish()
        {
        }
    }
}
