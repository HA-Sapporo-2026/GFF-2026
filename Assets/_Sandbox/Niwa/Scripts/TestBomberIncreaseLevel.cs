using UnityEngine;
using UnityEngine.InputSystem;

public class TestBomberIncreaseLevel : MonoBehaviour
{
    [SerializeField] InputActionReference levelAction;
    [SerializeField] PlayerWeaponBomber playerWeaponBomber;

    private void OnEnable()
    {
        levelAction.action.started += IncreaseLevel;
        levelAction.action?.Enable();
    }

    private void OnDisable()
    {
        levelAction.action.started -= IncreaseLevel;
        levelAction.action?.Disable();
    }

    public void IncreaseLevel(InputAction.CallbackContext context)
    {
        playerWeaponBomber.IncreasePowerLevel(50);
        playerWeaponBomber.IncreaseRangeLevel(50);
        playerWeaponBomber.IncreaseSpeedLevel(50);
        playerWeaponBomber.IncreaseRecoilLevel(50);

        Debug.Log("LevelUp");
    }
}
