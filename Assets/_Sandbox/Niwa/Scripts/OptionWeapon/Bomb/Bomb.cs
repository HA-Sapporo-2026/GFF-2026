using System.Buffers;
using GFF2026.InGame;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    int bombPower;
    float explosionRange;
    float bombspeed;
    float bombRecoil;

    void Update()
    {
        transform.position += transform.forward * bombspeed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        // IDamageableを継承したコンポーネントを持つ当たり判定と衝突していなければ何もしない
        if (!other.TryGetComponent<IDamageable>(out _)) { return; }

        // 不要なメモリ割り当てを避ける為ArrayPoolから配列を借りる
        var results = ArrayPool<Collider>.Shared.Rent(64);

        try
        {
            // 当たり判定の半径を算出する
            // 範囲ステータスは直径(パーツ単位)の為、半径として半分の値の0.5（1パーツ=0.5）を半径とする
            float radius = explosionRange / 2 * 0.5f;

            // 球体のレイキャストを行い範囲内にあるコライダーを取得する
            var hits = Physics.OverlapSphereNonAlloc(transform.position, radius, results);

            // 取得した数分でループを回す
            for (int i = 0; i < hits; i++)
            {
                // 取得したコライダーがIDamageableを持っていなければ次のループへすすむ
                if (!results[i].TryGetComponent<IDamageable>(out var damageable)) { continue; }

                // 範囲内のIDamageable（ブロックパーツ）にダメージを与える
                damageable.TakeDamage(bombPower);
            }
        }
        finally
        {
            // 借りた配列を必ず返す
            ArrayPool<Collider>.Shared.Return(results);
        }

        // 自身は破棄する
        Destroy(gameObject);
    }

    public void Initialized(int power, float range, float speed, float recoil)
    {
        bombPower = power;
        explosionRange = range;
        bombspeed = speed;
        bombRecoil = recoil;
    }
}
