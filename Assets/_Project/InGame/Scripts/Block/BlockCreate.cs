

using System.Collections.Generic;
using UnityEngine;

public class BlockCreate : MonoBehaviour
{
    //タスク
    //円の中心位置を算出
    //円の半径を算出
    //使用できるブロック数は割合ごとに決まる
    //パーツの数
    //総数
    //1600
    //ノーマルブロック640
    //特定のブロック480
    //その他160 + 160 + 160

    [SerializeField] GameObject blockPartsPrefab1;
    [SerializeField] GameObject blockPartsPrefab2;
    [SerializeField] GameObject blockPartsPrefab3;
    [SerializeField] GameObject blockPartsPrefab4;
    [SerializeField] GameObject blockPartsPrefab5;

    [SerializeField] int normalSize = 20;

    const int StageHeight = 60;
    const int StageWidth = 60;

    int[,] stageData = new int[StageHeight, StageWidth];

    void Start()
    {
        // ステージデータの初期化
        for (int x = 0; x < StageWidth; x++)
        {
            for (int z = 0; z < StageHeight; z++)
            {
                stageData[x, z] = 1;
            }
        }

        // 惑星の中心
        int centerX = StageWidth / 2;
        int centerZ = StageHeight / 2;

        // 惑星生成
        for (int x = 0; x < StageWidth; x++)
        {
            for (int z = 0; z < StageHeight; z++)
            {
                int dx = x - centerX;
                int dz = z - centerZ;

                // 円形判定
                float distance = Mathf.Sqrt(dx * dx + dz * dz);

                // 少しだけ半径を縮める
                float radius = normalSize - 0.5f;

                if (distance > radius)
                {
                    continue;
                }

                int type = stageData[x, z];

                if (type == 1)
                {
                    Instantiate(
                        blockPartsPrefab1,
                        new Vector3(x, 0, z),
                        Quaternion.identity
                    );
                }
                if (type == 2)
                {
                    Instantiate(
                        blockPartsPrefab2,
                        new Vector3(x, 0, z),
                        Quaternion.identity
                    );
                }
                if (type == 3)
                {
                    Instantiate(
                        blockPartsPrefab3,
                        new Vector3(x, 0, z),
                        Quaternion.identity
                    );
                }
                if (type == 4)
                {
                    Instantiate(
                      blockPartsPrefab4,
                      new Vector3(x, 0, z),
                      Quaternion.identity
                  );
                }
                if (type == 5)
                {
                    Instantiate(
                        blockPartsPrefab5,
                        new Vector3(x, 0, z),
                        Quaternion.identity
                    );
                }
            }
        }
    }
}


