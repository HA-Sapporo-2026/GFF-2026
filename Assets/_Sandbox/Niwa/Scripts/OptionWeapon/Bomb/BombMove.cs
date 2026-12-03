using GFF2026.InGame;
using UnityEngine;

public class BombMove : MonoBehaviour
{
    [SerializeField] SphereCollider  explosionrange;

    public bool isHit = false;

    public IWeaponStatus status;

    void Awake()
    {
        if (!TryGetComponent(out status))
        {
            Debug.LogError($"{name} に IPlayerWeapon を実装したコンポーネントがありません", this);
        }
    }

    private void Start()
    {
        explosionrange.enabled = false;
    }

    void Update()
    {
        transform.position += transform.forward * status.AttackSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isHit) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            isHit = true;
            explosionrange.radius = status.AttackRange / 2;
            explosionrange.enabled = true;
        }
    }
}
