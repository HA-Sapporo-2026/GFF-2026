using UnityEngine;

public interface IWeaponStatus
{
    /// <summary>
    /// 攻撃力
    /// </summary>
    int AttackPower { get; }

    /// <summary>
    /// 攻撃範囲
    /// </summary>
    float AttackRange { get; }

    /// <summary>
    /// 攻撃速度
    /// </summary>
    float AttackSpeed { get; }

    /// <summary>
    /// 反動
    /// </summary>
    float AttackRecoil { get; }

    /// <summary>
    /// 発射数
    /// </summary>
    int AttackNumber { get; }
}
