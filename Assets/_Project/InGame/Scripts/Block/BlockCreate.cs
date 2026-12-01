
using UnityEngine;
using System.Collections.Generic;

public class BlockCreate : MonoBehaviour
{
    [SerializeField] GameObject blockPartsPrefab1;//パーツの種類1
    [SerializeField] GameObject blockPartsPrefab2;//パーツの種類2
    [SerializeField] GameObject blockPartsPrefab3;//パーツの種類3
    [SerializeField] GameObject blockPartsPrefab4;//パーツの種類4
    [SerializeField] GameObject blockPartsPrefab5;//パーツの種類5


    private int randomSize = 5;//生成する星の大きさ
    [SerializeField] int blockObj = 5;//生成する星の数

    [Header("生成範囲 (X,Z)")]
    public Vector2 spawnRangeX = new Vector2(-50f, 50f);//X座標の範囲
    public Vector2 spawnRangeZ = new Vector2(-50f, 50f);//Z座標の範囲

    [Header("ブロック同士の間隔")]
    [SerializeField] float blockSpacing = 5f;//星同士の距離

    // 生成済みブロックの位置と半径
    List<Vector3> usedPositions = new List<Vector3>();//生成済みブロックの位置を保存する。
    List<float> usedRadii = new List<float>();//生成済みブロックの半径を保存する。

    void Start()
    {
        // ブロックを複数生成
        for (int i = 0; i < blockObj; i++)
        {
            // 生成するPrefabをランダムに選択
            GameObject randomPrefab;

            int type = Random.Range(0, 5);

            if (type == 0)
            {
                randomPrefab = blockPartsPrefab1;
            }
            else if (type == 1)
            {
                randomPrefab = blockPartsPrefab2;
            }
            else if (type == 2)
            {
                randomPrefab = blockPartsPrefab3;
            }
            else if (type == 3)
            {
                randomPrefab = blockPartsPrefab4;
            }
            else
            {
                randomPrefab = blockPartsPrefab5;
            }

            // ブロックのサイズを決定
            int typeSize = Random.Range(0, 3);

            if (typeSize == 0)
            {
                randomSize = 10;
            }
            else if (typeSize == 1)
            {
                randomSize = 20;
            }
            else
            {
                randomSize = 30;
            }

            // ブロックの半径
            float radius = randomSize / 2f;

            // 重ならない生成位置を探す
            Vector3 spawnPoint = Vector3.zero;//最終的な生成位置。

            int maxAttempts = 100;//位置を探す最大回数。
            bool validPosition = false;//正しい生成位置が見つかったかどうか。

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                Vector3 candidate = new Vector3(
                    Random.Range(spawnRangeX.x, spawnRangeX.y),
                    0f,
                    Random.Range(spawnRangeZ.x, spawnRangeZ.y)
                );//仮の生成位置

                if (!IsOverlapping(candidate, radius))
                {
                    spawnPoint = candidate;
                    validPosition = true;
                    break;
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
                    float distance = Mathf.Sqrt(x * x + z * z);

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
                            // パーツごとにPrefabをランダム選択
                            int partType = Random.Range(0, 10);

                            GameObject partPrefab;

                            if (partType <= 3)
                            {
                                partPrefab = blockPartsPrefab1;
                            }
                            else if (partType >3 && partType < 7)
                            {
                                partPrefab = blockPartsPrefab2;
                            }
                            else if (partType > 6 && partType < 8)
                            {
                                partPrefab = blockPartsPrefab3;
                            }
                            else if (partType > 7 && partType < 9)
                            {
                                partPrefab = blockPartsPrefab4;
                            }
                            else
                            {
                                partPrefab = blockPartsPrefab5;
                            }

                            // 選択したPrefabを生成
                            GameObject part = Instantiate(
                                partPrefab,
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
