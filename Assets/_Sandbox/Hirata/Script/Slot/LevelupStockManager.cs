using System.Collections.Generic;
using UnityEngine;

namespace Sandbox.Hirata
{
    /// <summary>
    /// レベルアップ玉の保留一覧を管理するクラス
    /// </summary>
    public class LevelUpStockManager : MonoBehaviour
    {
        // レベルアップ玉を順番に保管するリスト
        private List<LevelUpOrbData> stock = new List<LevelUpOrbData>();

        /// <summary>
        /// 保留の一番右に玉を追加する
        /// </summary>
        public void AddStock(LevelUpOrbData orb)
        {
            stock.Add(orb);
        }

        /// <summary>
        /// 一番左の玉を取得する
        /// </summary>
        public LevelUpOrbData GetFrontStock()
        {
            // 保留がない場合はnullを返す
            if (stock.Count == 0)
            {
                return null;
            }

            // リストの先頭にある玉を返す
            return stock[0];
        }

        /// <summary>
        /// 一番左の玉を削除する
        /// </summary>
        public void RemoveFrontStock()
        {
            // 保留がない場合は何もしない
            if (stock.Count == 0)
            {
                return;
            }

            // リストの先頭の要素を削除する
            stock.RemoveAt(0);
        }

        /// <summary>
        /// 指定した位置にある玉を取得する
        /// </summary>
        public LevelUpOrbData GetStockAt(int index)
        {
            // 指定した位置がリストの範囲外ならnullを返す
            if (index < 0 || index >= stock.Count)
            {
                return null;
            }

            return stock[index];
        }

        /// <summary>
        /// 現在の保留数を取得する
        /// </summary>
        public int GetStockCount()
        {
            return stock.Count;
        }
    }
}
