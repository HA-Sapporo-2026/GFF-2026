using GFF2026.InGame;
using UnityEngine;

public class BombMove : MonoBehaviour
{
    [SerializeField] SphereCollider  explosionrange;

    public bool isHit = false;

    public int bombPower;
    public float explosionRange;
    public float bombspeed;

    private void Start()
    {
        explosionrange.enabled = false;
        Debug.Log(explosionRange);
    }

    void Update()
    {
        transform.position += transform.forward * bombspeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isHit) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            isHit = true;
            explosionrange.radius = explosionRange / 2;
            explosionrange.enabled = true;
        }
    }

    public void Initialized(int power, float range, float speed)
    {
        bombPower = power;
        explosionRange = range;
        bombspeed = speed;
    }
}
