using UnityEngine;

public static class BomberStatusDefinition
{
    // レベルを元に威力を返す処理
    public static int GetPower()
    {
        return 6;
    }

    //レベルを元に範囲を返す処理
    public static float GetRange()
    {
        return 0.2f;
    }

    //レベルを元に発射数を返す処理
    public static int GetNumber(int level)
    {
        if (level % 5 == 0)
            return 1;

        return 0;
    }

    //レベルを元に速度を返す処理
    public static float Getspeed(int level)
    {
        return 0.02f;
    }

    //レベルを元に反動を返す処理
    public static float GetRecoil(int level)
    {
        return 0.2f;
    }
}
