using Sandbox.Hirata;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sandbox.Hirata
{
    /// <summary>
    /// レベルアップ玉の獲得と使用を制御し、抽選や保留管理を連携するクラス
    /// </summary>
    public class LevelUpOrbController : MonoBehaviour
    {
        [SerializeField] LevelUpLottery lottery;
        [SerializeField] LevelUpStockManager stockManager;
        [SerializeField] LevelUpStockView stockView;

        // 保留の使用中かどうか
        private bool isUsingOrb;

        private void Update()
        {
            // キーボードが接続されていない場合
            if (Keyboard.current == null)
            {
                return;
            }

            // スペースキーが押されたら玉を獲得する
            if (Keyboard.current.spaceKey.wasPressedThisFrame && !isUsingOrb)
            {
                ObtainOrb();
            }

            // Eキーで一番左の玉を使用する
            if (Keyboard.current.eKey.wasPressedThisFrame && !isUsingOrb)
            {
                StartCoroutine(UseFrontOrb());
            }
        }

        // レベルアップ玉を獲得する
        public void ObtainOrb()
        {
            // 玉の色と変化保留かどうかを抽選する
            LevelUpOrbData orb = lottery.Draw();

            // 抽選結果を保留に追加する
            stockManager.AddStock(orb);

            // 変化保留なら先バレ音を再生する
            if (orb.IsChange)
            {
                stockView.PlayChangeHoldSound();
            }

            // UIの表示を更新する
            stockView.Refresh();

            // 現在の保留数を取得する
            int stockCount = stockManager.GetStockCount();

            Debug.Log($"玉を獲得！ 色：{orb.Color} / 変化：{orb.IsChange} / 保留数：{stockCount}");
        }

        // 一番左の保留を使用する
        private IEnumerator UseFrontOrb()
        {
            // 変化保留の公開中は使用できない
            if (isUsingOrb || stockView.IsRevealing)
            {
                yield break;
            }

            // 一番左の玉を取得する
            LevelUpOrbData orb = stockManager.GetFrontStock();

            // 保留がない場合
            if (orb == null)
            {
                Debug.Log("使用できる保留がありません");
                yield break;
            }

            isUsingOrb = true;

            Debug.Log($"玉を使用！ 色：{orb.Color}");

            // 一番左の保留を上昇・透明化させる
            yield return stockView.PlayFrontUseAnimation();

            // 使用した保留を削除する
            stockManager.RemoveFrontStock();

            // 残りの保留を左に移動させる
            yield return stockView.PlayShiftLeftAnimation();

            // UIを更新する
            stockView.Refresh();

            isUsingOrb = false;
        }
    }
}
