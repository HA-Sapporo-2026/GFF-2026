
using Sandbox.Hirata;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Sandbox.Hirata
{
    /// <summary>
    /// レベルアップ玉の保留表示やアニメーション、音声を管理するクラス
    /// </summary>
    public class LevelUpStockView : MonoBehaviour
    {
        [SerializeField] LevelUpStockManager stockManager;

        // アニメーション時間
        [SerializeField] float useDuration = 1f;
        [SerializeField] float revealDelay = 3f;
        [SerializeField] float shiftDuration = 0.25f;

        // 音声
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip changeHoldSound;
        [SerializeField] AudioClip redHoldSound;
        [SerializeField] AudioClip goldHoldSound;
        [SerializeField] AudioClip rainbowHoldSound;

        // 保留を表示するImage
        [SerializeField] Image[] stockImages;

        // 表示用の画像
        [SerializeField] Sprite unknownSprite;
        [SerializeField] Sprite changeSprite;

        // 色ごとの画像
        [SerializeField] Sprite blueSprite;
        [SerializeField] Sprite greenSprite;
        [SerializeField] Sprite redSprite;
        [SerializeField] Sprite goldSprite;
        [SerializeField] Sprite rainbowSprite;

        // 各保留の本来の表示位置
        private Vector2[] stockPositions;

        // 移動開始位置
        private Vector2[] startPositions;

        // 変化保留の色を公開中かどうか
        private bool isRevealing;

        public bool IsRevealing => isRevealing;

        private void Awake()
        {
            stockPositions = new Vector2[stockImages.Length];
            startPositions = new Vector2[stockImages.Length];

            // 各Imageの初期位置を保存する
            for (int i = 0; i < stockImages.Length; i++)
            {
                stockPositions[i] =
                    stockImages[i].rectTransform.anchoredPosition;
            }
        }

        /// <summary>
        /// 保留の表示を更新する
        /// </summary>
        public void Refresh()
        {
            for (int i = 0; i < stockImages.Length; i++)
            {
                // Imageの位置を本来の位置に戻す
                stockImages[i].rectTransform.anchoredPosition =
                    stockPositions[i];

                // 透明度と表示色を元に戻す
                stockImages[i].color = Color.white;

                // 保留が存在しない位置は非表示にする
                if (i >= stockManager.GetStockCount())
                {
                    stockImages[i].gameObject.SetActive(false);
                    continue;
                }

                stockImages[i].gameObject.SetActive(true);

                LevelUpOrbData orb = stockManager.GetStockAt(i);

                // 一番左の保留を大きくする
                stockImages[i].transform.localScale =
                    i == 0 ? Vector3.one * 1.2f : Vector3.one;

                // 変化保留で、まだ色が公開されていない場合
                if (orb.IsChange && !orb.IsRevealed)
                {
                    // 変化保留の画像を表示する
                    stockImages[i].sprite = changeSprite;

                    // 一番左に来たら3秒後に色を公開する
                    if (i == 0 && !isRevealing)
                    {
                        isRevealing = true;
                        StartCoroutine(RevealAfterDelay(orb));
                    }
                }
                // 一番左の保留で、色が公開されている場合
                else if (i == 0)
                {
                    // 本来の色の画像を表示する
                    stockImages[i].sprite = GetColorSprite(orb.Color);

                    // 色に応じた音を再生する
                    PlayColorSound(orb);
                }
                // それ以外の通常保留
                else
                {
                    // 未公開の画像を表示する
                    stockImages[i].sprite = unknownSprite;
                }
            }
        }

        /// <summary>
        /// 色に対応した画像を取得する
        /// </summary>
        private Sprite GetColorSprite(LevelUpColor color)
        {
            switch (color)
            {
                case LevelUpColor.Blue:
                    return blueSprite;

                case LevelUpColor.Green:
                    return greenSprite;

                case LevelUpColor.Red:
                    return redSprite;

                case LevelUpColor.Gold:
                    return goldSprite;

                case LevelUpColor.Rainbow:
                    return rainbowSprite;

                default:
                    return unknownSprite;
            }
        }

        /// <summary>
        /// 変化保留を獲得したときの音
        /// </summary>
        public void PlayChangeHoldSound()
        {
            if (audioSource != null && changeHoldSound != null)
            {
                audioSource.PlayOneShot(changeHoldSound);
            }
        }

        /// <summary>
        /// 色が公開されたときの専用音
        /// </summary>
        private void PlayColorSound(LevelUpOrbData orb)
        {
            // すでに音を再生している場合は何もしない
            if (orb.IsSoundPlayed)
            {
                return;
            }

            AudioClip sound = null;

            switch (orb.Color)
            {
                case LevelUpColor.Red:
                    sound = redHoldSound;
                    break;

                case LevelUpColor.Gold:
                    sound = goldHoldSound;
                    break;

                case LevelUpColor.Rainbow:
                    sound = rainbowHoldSound;
                    break;
            }

            // 音声が設定されている場合だけ再生する
            if (audioSource != null && sound != null)
            {
                audioSource.PlayOneShot(sound);
            }

            // 再生済みにする
            orb.MarkSoundPlayed();
        }

        /// <summary>
        /// 一番左の保留を上昇・透明化させる
        /// </summary>
        public IEnumerator PlayFrontUseAnimation()
        {
            Image frontImage = stockImages[0];
            RectTransform rect = frontImage.rectTransform;

            Vector2 startPosition = rect.anchoredPosition;
            Color startColor = frontImage.color;

            // 玉1個分上の位置を計算する
            float distance = rect.rect.height * rect.localScale.y;
            Vector2 endPosition =
                startPosition + Vector2.up * distance;

            float elapsedTime = 0f;

            while (elapsedTime < useDuration)
            {
                elapsedTime += Time.deltaTime;

                float progress =
                    Mathf.Clamp01(elapsedTime / useDuration);

                // 上昇させる
                rect.anchoredPosition =
                    Vector2.Lerp(startPosition, endPosition, progress);

                // 徐々に透明にする
                Color color = startColor;
                color.a = Mathf.Lerp(startColor.a, 0f, progress);
                frontImage.color = color;

                yield return null;
            }

            // 最終位置と透明度を設定する
            rect.anchoredPosition = endPosition;

            Color finalColor = startColor;
            finalColor.a = 0f;
            frontImage.color = finalColor;
        }

        /// <summary>
        /// 残りの保留を左に移動させる
        /// </summary>
        public IEnumerator PlayShiftLeftAnimation()
        {
            int moveCount = Mathf.Min(
                stockManager.GetStockCount(),
                stockImages.Length - 1
            );

            // 移動開始位置を保存する
            for (int i = 0; i < moveCount; i++)
            {
                startPositions[i] =
                    stockImages[i + 1].rectTransform.anchoredPosition;
            }

            float elapsedTime = 0f;

            // 残っている保留がある場合だけ移動させる
            while (elapsedTime < shiftDuration && moveCount > 0)
            {
                elapsedTime += Time.deltaTime;

                float progress =
                    Mathf.Clamp01(elapsedTime / shiftDuration);

                for (int i = 0; i < moveCount; i++)
                {
                    stockImages[i + 1].rectTransform.anchoredPosition =
                        Vector2.Lerp(
                            startPositions[i],
                            stockPositions[i],
                            progress
                        );
                }

                yield return null;
            }

            // 使用したImageを取得する
            Image usedImage = stockImages[0];

            // Imageの順番を左に詰める
            for (int i = 0; i < stockImages.Length - 1; i++)
            {
                stockImages[i] = stockImages[i + 1];
            }

            // 使用したImageを最後に移動する
            stockImages[stockImages.Length - 1] = usedImage;

            // 各Imageを本来の位置に戻す
            for (int i = 0; i < stockImages.Length; i++)
            {
                stockImages[i].rectTransform.anchoredPosition =
                    stockPositions[i];

                stockImages[i].transform.localScale = Vector3.one;

                stockImages[i].color = Color.white;
            }
        }

        /// <summary>
        /// 3秒後に変化保留の色を公開する
        /// </summary>
        private IEnumerator RevealAfterDelay(LevelUpOrbData orb)
        {
            yield return new WaitForSeconds(revealDelay);

            // 色を公開済みにする
            orb.Reveal();

            isRevealing = false;

            // UIを更新して本来の色を表示する
            Refresh();
        }
    }

}
