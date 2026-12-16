using TMPro;
using UnityEngine;

namespace Assets.Game.UI
{
    public class TowerInfoScreen : UIScreen
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _damageText;
        [SerializeField] private TextMeshProUGUI _rangeText;

        public void SetTowerName(string name)
        {
            _nameText.SetText($"Name: {name}");
        }

        public void SetTowerDamage(float damage)
        {
            _damageText.SetText("Damage: {0}", damage);
        }

        public void SetTowerRange(float range)
        {
            _rangeText.SetText("Range: {0}", range);
        }
    }
}
