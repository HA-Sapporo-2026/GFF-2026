using GFF2026.InGame;
using UnityEngine;

public class BombMove : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] Collider explosionrange;

    public bool isHit = false;

    private void Start()
    {
        explosionrange.enabled = false;
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isHit) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            Debug.Log("BombHit");
            isHit = true;
            explosionrange.enabled = true;
        }
    }
}
