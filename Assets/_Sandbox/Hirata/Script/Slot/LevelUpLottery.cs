using UnityEngine;
using Sandbox.Hirata;

namespace Sandbox.Hirata
{
    /// <summary>
    /// レベルアップ玉の抽選を管理するクラス
    /// </summary>
    public class LevelUpLottery : MonoBehaviour
    {
        /// <summary>
        /// レベルアップ玉の抽選を行う
        /// </summary>
        public LevelUpOrbData Draw()
        {
            // 玉の色を抽選する
            LevelUpColor color = DrawColor();

            // 抽選した色に応じて変化保留になるか抽選する
            bool isChange = DrawChange(color);

            // 抽選結果を保存する玉のデータを作成する
            LevelUpOrbData orb = new LevelUpOrbData();

            // 抽選した色と変化保留かどうかを設定する
            orb.SetResult(color, isChange);

            return orb;
        }

        /// <summary>
        /// 玉の色を確率で抽選する
        /// </summary>
        private LevelUpColor DrawColor()
        {
            // 0～99のランダムな整数を取得する
            int randomValue = Random.Range(0, 100);

            // 70%の確率で青を選択する
            if (randomValue < 70)
            {
                return LevelUpColor.Blue;
            }
            // 20%の確率で緑を選択する
            else if (randomValue < 90)
            {
                return LevelUpColor.Green;
            }
            // 5%の確率で赤を選択する
            else if (randomValue < 95)
            {
                return LevelUpColor.Red;
            }
            // 3%の確率で金を選択する
            else if (randomValue < 98)
            {
                return LevelUpColor.Gold;
            }
            // 残り2%で虹を選択する
            else
            {
                return LevelUpColor.Rainbow;
            }
        }

        /// <summary>
        /// 抽選された色に応じて変化保留になるか抽選する
        /// </summary>
        private bool DrawChange(LevelUpColor color)
        {
            // 色ごとの変化保留の発生確率
            int changeRate = 0;

            switch (color)
            {
                case LevelUpColor.Blue:
                    changeRate = 0;
                    break;

                case LevelUpColor.Green:
                    changeRate = 20;
                    break;

                case LevelUpColor.Red:
                    changeRate = 30;
                    break;

                case LevelUpColor.Gold:
                    changeRate = 50;
                    break;

                case LevelUpColor.Rainbow:
                    changeRate = 50;
                    break;
            }

            // 0～99のランダムな整数を取得する
            int randomValue = Random.Range(0, 100);

            // 抽選値が発生確率未満なら変化保留にする
            return randomValue < changeRate;
        }
    }
}
