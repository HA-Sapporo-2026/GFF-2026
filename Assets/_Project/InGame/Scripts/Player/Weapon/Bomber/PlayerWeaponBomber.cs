using UnityEngine;
using UnityEngine.InputSystem;

namespace GFF2026.InGame
{
    public class PlayerWeaponBomber : MonoBehaviour, IPlayerWeapon
    {
        const int MaxLevel = 50;

        [SerializeField] Transform player;
        [SerializeField] Bomb bombPrefab;
        [SerializeField] int angle = 5;
        [SerializeField] InputActionReference shootAction;
        [SerializeField] float coolTime = 15f;

        private float nextFireTime = 0f;
        IPlayerWeapon weapon;

        public int PowerLevel { get; private set; }

        public int RangeLevel { get; private set; }

        public int SpeedLevel { get; private set; }

        public int RecoilLevel { get; private set; }

        private void OnEnable()
        {
            shootAction.action.started += OnPress;
            shootAction.action?.Enable();
        }

        private void OnDisable()
        {
            shootAction.action.started -= OnPress;
            shootAction.action?.Disable();
        }

        void Awake()
        {
            if (!TryGetComponent(out weapon))
            {
                Debug.LogError($"{name} に IPlayerWeapon を実装したコンポーネントがありません", this);
            }

        }

        public void ThrowBombs()
        {
            int power = BomberStatusDefinition.GetPower(weapon.PowerLevel);
            float range = BomberStatusDefinition.GetRange(weapon.RangeLevel);
            float speed = BomberStatusDefinition.Getspeed(weapon.SpeedLevel);
            float recoil = BomberStatusDefinition.GetRecoil(weapon.RecoilLevel);
            float number = 2;
            if (weapon.RecoilLevel % 5 == 0)
            {
                number += weapon.RecoilLevel / 5;
            }

            for (int i = 0; i < number; i++)
            {
                angle = Random.Range(0, 8);

                Bomb bomb = Instantiate(
                    bombPrefab,
                    player.position,
                    Quaternion.Euler(0, angle * 45, 0)
                );

                bomb.Initialized(power, range, speed, recoil);
            }
        }

        void OnPress(InputAction.CallbackContext context)
        {
            if (Time.time < nextFireTime) return;

            ThrowBombs();

            nextFireTime = Time.time + coolTime;
        }

        public void IncreasePowerLevel(int increaseLevel = 1)
        {
            PowerLevel = Mathf.Min(PowerLevel + increaseLevel, MaxLevel);
        }

        public void IncreaseRangeLevel(int increaseLevel = 1)
        {
            RangeLevel = Mathf.Min(RangeLevel + increaseLevel, MaxLevel);
        }

        public void IncreaseSpeedLevel(int increaseLevel = 1)
        {
            SpeedLevel = Mathf.Min(SpeedLevel + increaseLevel, MaxLevel);
        }

        public void IncreaseRecoilLevel(int increaseLevel = 1)
        {
            RecoilLevel = Mathf.Min(RecoilLevel + increaseLevel, MaxLevel);
        }
    }

}
