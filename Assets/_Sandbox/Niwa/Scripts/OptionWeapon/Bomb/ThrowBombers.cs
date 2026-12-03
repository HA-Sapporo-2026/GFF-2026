using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThrowBombers : MonoBehaviour
{
    [SerializeField] GameObject bomb;
    [SerializeField] Transform player;
    [SerializeField]int angle = 5;
    [SerializeField] InputActionReference shootAction;
    [SerializeField] float coolTime = 5f;

    private float nextFireTime = 0f;
    IWeaponStatus status;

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
        if (!TryGetComponent(out status))
        {
            Debug.LogError($"{name} に IPlayerWeapon を実装したコンポーネントがありません", this);
        }
    }

    //private void Start()
    //{
    //    ThrowBomb();
    //}

    public void ThrowBomb()
    {
        Debug.Log($"ThrowBomb Called: AttackNumber = {status.AttackNumber}");

        for (int i = 0; i < status.AttackNumber; i++)
        {
            angle = Random.Range(0, 8);

            GameObject bomber = Instantiate(
                bomb,
                player.position,
                Quaternion.Euler(0, angle * 45, 0)
            );
        }
    }

    void OnPress(InputAction.CallbackContext context)
    {
        if (Time.time < nextFireTime) return;

        ThrowBomb();

        nextFireTime = Time.time + coolTime;
    }
}
