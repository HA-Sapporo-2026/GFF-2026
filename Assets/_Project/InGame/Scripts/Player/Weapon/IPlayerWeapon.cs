using UnityEngine;

namespace GFF2026.InGame
{
    /// <summary>
    /// オプション武器の各ステータスのレベルと処理を定義したインターフェース
    /// </summary>
    public interface IPlayerWeapon
    {
        /// <summary>
        /// 現在の威力レベル値
        /// </summary>
        int PowerLevel { get; }

        /// <summary>
        /// 現在の範囲レベル値
        /// </summary>
        int RangeLevel { get; }

        /// <summary>
        /// 現在の速度レベル値
        /// </summary>
        int SpeedLevel { get; }

        /// <summary>
        /// 現在の反動レベル値
        /// </summary>
        int RecoilLevel { get; }

        /// <summary>
        /// このオプション武器の威力レベルを上げる処理
        /// </summary>
        /// <param name="increaseLevel">威力レベルに加算する値</param>
        void IncreasePowerLevel(int increaseLevel = 1);

        /// <summary>
        /// このオプション武器の範囲レベルを上げる処理
        /// </summary>
        /// <param name="increaseLevel">範囲レベルに加算する値</param>
        void IncreaseRangeLevel(int increaseLevel = 1);

        /// <summary>
        /// このオプション武器の速度レベルを上げる処理
        /// </summary>
        /// <param name="increaseLevel">速度レベルに加算する値</param>
        void IncreaseSpeedLevel(int increaseLevel = 1);

        /// <summary>
        /// このオプション反動の速度レベルを上げる処理
        /// </summary>
        /// <param name="increaseLevel">反動レベルに加算する値</param>
        void IncreaseRecoilLevel(int increaseLevel = 1);

        // 同様に範囲、速度、反動のレベルを上げる処理も定義する
    }
}
