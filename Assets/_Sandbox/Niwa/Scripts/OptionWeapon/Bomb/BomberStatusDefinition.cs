using UnityEngine;

public static class BomberStatusDefinition
{
    // レベルを元に威力を返す処理
    public static int GetPower(int level)
    {
        return 6 * level + 150;
    }

    //レベルを元に範囲を返す処理
    public static float GetRange(int level)
    {
        return 0.2f * level + 16;
    }

    //レベルを元に速度を返す処理
    public static float Getspeed(int level)
    {
        return 0.02f * level + 1;
    }

    //レベルを元に反動を返す処理
    public static float GetRecoil(int level)
    {
        return 1 - 0.02f * level;
    }
}
