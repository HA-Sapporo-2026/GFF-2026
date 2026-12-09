using UnityEngine;
using System.Collections.Generic;

public class BlockCreate : MonoBehaviour
{
    [SerializeField] GameObject blockPartsPrefab1;//パーツの種類1
    [SerializeField] GameObject blockPartsPrefab2;//パーツの種類2
    [SerializeField] GameObject blockPartsPrefab3;//パーツの種類3
    [SerializeField] GameObject blockPartsPrefab4;//パーツの種類4
    [SerializeField] GameObject blockPartsPrefab5;//パーツの種類5

    private int randomSize;//生成する星の大きさ
    [SerializeField] int sSize;//小さい星の大きさ
    [SerializeField] int mSize;//普通の星の大きさ
    [SerializeField] int lSize;//大きい星の大きさ

    [SerializeField] int normalSize = 100;//1個の星の大きさ
    [SerializeField] int blockObj = 5;//生成する星の数

    [Header("ブロック同士の間隔")]
    [SerializeField] float blockSpacing = 5f;//星同士の距離

    // 生成済みブロックの位置と半径
    List<Vector3> usedPositions = new List<Vector3>();//生成済みブロックの位置を保存する。
    List<float> usedRadii = new List<float>();//生成済みブロックの半径を保存する。

    void Start()
    {
        //大きい1つの惑星を作成
        // ブロックの半径
        float radius2 = normalSize / 2f;

        // 親ブロックを生成
        GameObject block2 = new GameObject("NormalBlock");
        block2.transform.position = new Vector3(0, -1, 0);

        // 円形にブロックを配置
        for (int x = -normalSize / 2; x <= normalSize / 2; x++)
        {
            for (int z = -normalSize / 2; z <= normalSize / 2; z++)
            {
                float distance = Mathf.Sqrt(x * x + z * z);//円形にするための処理

                if (distance > (normalSize / 2f) - 0.5f)
                    continue;

                // 4つのパーツをまとめる親
                GameObject partGroup = new GameObject("PartGroup");

                partGroup.transform.SetParent(block2.transform);
                partGroup.transform.localPosition = new Vector3(x, 0, z);

                // パーツを4つ生成
                for (float px = 0; px < 1; px += 0.5f)
                {
                    for (float pz = 0; pz < 1; pz += 0.5f)
                    {
                        GameObject part2 = Instantiate(
                            blockPartsPrefab1,
                            partGroup.transform
                        );

                        part2.transform.localPosition = new Vector3(px, 0, pz);
                    }
                }


            }
        }

        // ブロックを複数生成
        for (int i = 0; i < blockObj; i++)
        {
            // 生成するPrefabをランダムに選択
            GameObject randomPrefab;

            int type = Random.Range(0, 6);

            if (type <= 2)//3割生成される
            {
                randomPrefab = blockPartsPrefab2;
            }
            else if (type == 3)//1割生成される
            {
                randomPrefab = blockPartsPrefab3;
            }
            else if (type == 4)//1割生成される
            {
                randomPrefab = blockPartsPrefab4;
            }
            else                            //1割生成される
            {
                randomPrefab = blockPartsPrefab5;
            }

            // ブロックのサイズを決定
            int typeSize = Random.Range(0, 3);

            if (typeSize == 0)
            {
                randomSize = sSize;
            }
            else if (typeSize == 1)
            {
                randomSize = mSize;
            }
            else
            {
                randomSize = lSize;
            }

            // ブロックの半径
            float radius = randomSize / 2f;

            // 重ならない生成位置を探す
            Vector3 spawnPoint = Vector3.zero;//最終的な生成位置。

            int maxAttempts = 100;//位置を探す最大回数。
            bool validPosition = false;//正しい生成位置が見つかったかどうか。


            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                // 最初の円の内側からランダムな位置を取得
                Vector2 randomPos = Random.insideUnitCircle * radius2;

                Vector3 candidate = new Vector3(
                    randomPos.x,
                    0f,
                    randomPos.y
                );

                // ブロック全体が最初の円の内側に収まるか確認
                float distanceFromCenter = Vector2.Distance(
                    new Vector2(candidate.x, candidate.z),
                    Vector2.zero
                );

                if (distanceFromCenter + radius > radius2)
                    continue;

                // ほかのブロックと重ならないか確認
                if (!IsOverlapping(candidate, radius))
                {
                    spawnPoint = candidate;
                    validPosition = true;
                    break;
                }
                //重なった場合
                else
                {
                    Debug.Log("パーツが重なった");
                    //ノーマルブロックのパーツだけ消す

                }
            }

            // 位置が見つからなければ生成しない
            if (!validPosition)
            {
                Debug.Log("重ならない生成位置が見つかりませんでした");
                continue;
            }

            // 位置と半径を保存
            usedPositions.Add(spawnPoint);
            usedRadii.Add(radius);

            // 親ブロックを生成
            GameObject block = new GameObject("Block");
            block.transform.position = spawnPoint;

            // 円形にブロックを配置
            for (int x = -randomSize / 2; x <= randomSize / 2; x++)
            {
                for (int z = -randomSize / 2; z <= randomSize / 2; z++)
                {
                    float distance = Mathf.Sqrt(x * x + z * z);//円形にするための処理

                    if (distance > (randomSize / 2f) - 0.5f)
                        continue;

                    // 4つのパーツをまとめる親
                    GameObject partGroup = new GameObject("PartGroup");

                    partGroup.transform.SetParent(block.transform);
                    partGroup.transform.localPosition = new Vector3(x, 0, z);

                    // パーツを4つ生成
                    for (float px = 0; px < 1; px += 0.5f)
                    {
                        for (float pz = 0; pz < 1; pz += 0.5f)
                        {
                            GameObject part = Instantiate(
                                randomPrefab,
                                partGroup.transform
                            );

                            part.transform.localPosition = new Vector3(px, 0, pz);
                        }
                    }
                }
            }
        }
    }

    // ブロック同士が重なるか判定
    bool IsOverlapping(Vector3 position, float radius)
    {
        for (int i = 0; i < usedPositions.Count; i++)
        {
            float distance = Vector2.Distance(
                new Vector2(position.x, position.z),
                new Vector2(usedPositions[i].x, usedPositions[i].z)
            );

            // 2つのブロックの半径と間隔を考慮
            if (distance < radius + usedRadii[i] + blockSpacing)
            {
                return true;
            }
        }

        return false;
    }
}
