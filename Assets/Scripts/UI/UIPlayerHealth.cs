using UnityEngine;
using UnityEngine.UI;
//показывает хп игрока на полоске Slider

namespace MetroPlatform
{
    public class UIPlayerHealth : MonoBehaviour
    {
        [SerializeField] private Slider _playerHealthSlider;//полоска на экране
        [SerializeField] private BaseHealth _health;//хп игрока

        private void Start()
        {
        }

        private void Update()
        {
            _playerHealthSlider.value = _health.HealthNorm;//каждый кадр 
        }
    }
}
