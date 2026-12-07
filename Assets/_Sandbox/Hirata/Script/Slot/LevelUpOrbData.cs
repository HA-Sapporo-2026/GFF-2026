namespace Sandbox.Hirata
{
    /// <summary>
    /// レベルアップ玉1個分の情報を管理するクラス
    /// </summary>
    [System.Serializable]
    public class LevelUpOrbData
    {
        // 内部で決定したレベルアップ玉の色
        public Sandbox.Hirata.LevelUpColor Color { get; private set; }

        // 変化保留かどうか
        public bool IsChange { get; private set; }

        // 色がプレイヤーに公開されたかどうか
        public bool IsRevealed { get; private set; }

        // 色公開時の専用音を再生したかどうか
        public bool IsSoundPlayed { get; private set; }

        /// <summary>
        /// 抽選結果を設定する
        /// </summary>
        public void SetResult(Sandbox.Hirata.LevelUpColor color, bool isChange)
        {
            Color = color;
            IsChange = isChange;
        }

        /// <summary>
        /// 玉の色を公開済みにする
        /// </summary>
        public void Reveal()
        {
            IsRevealed = true;
        }

        /// <summary>
        /// 色公開時の音を再生済みにする
        /// </summary>
        public void MarkSoundPlayed()
        {
            IsSoundPlayed = true;
        }
    }
}
