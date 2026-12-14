using GFF2026.InGame;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] SphereCollider  explosionrange;

    public bool isHit = false;

    public int bombPower;
    public float explosionRange;
    public float bombspeed;
    public float bombRecoil;

    private void Start()
    {
        explosionrange.enabled = false;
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
            explosionrange.radius = explosionRange / 4;
            explosionrange.enabled = true;
        }
    }

    public void Initialized(int power, float range, float speed, float recoil)
    {
        bombPower = power;
        explosionRange = range;
        bombspeed = speed;
        bombRecoil = recoil;
    }
}
