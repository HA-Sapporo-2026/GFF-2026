using GFF2026.InGame;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] BombMove bombMove;
    [SerializeField] GameObject bomb;


    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            Debug.Log("ExplosionHit");
            damageable.TakeDamage(bombMove.status.AttackPower);
            bombMove.isHit = false;
            Destroy(bomb);
        }
    }
}
