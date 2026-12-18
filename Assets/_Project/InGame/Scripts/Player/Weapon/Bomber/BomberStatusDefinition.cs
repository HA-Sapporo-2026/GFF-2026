using UnityEngine;

namespace GFF2026.InGame
{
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
            return level * 0.2f + 16;
        }

        //レベルを元に速度を返す処理
        public static float Getspeed(int level)
        {
            return 0.02f * level + 1;
        }

        //レベルを元に反動を返す処理
        public static float GetRecoil(int level)
        {
            return (50 - level) / 50.0f;
        }
    }

}