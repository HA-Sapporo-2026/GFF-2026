using UnityEngine;

public class BombStatus : MonoBehaviour, IWeaponStatus
{
    [SerializeField] int initialAttackPower = 150;  //攻撃力の初期値
    [SerializeField] float initialAttackRange = 16.0f;  //攻撃範囲の初期値
    [SerializeField] float initialAttackSpeed = 1.0f;  //攻撃速度の初期値
    [SerializeField] float initialAttackRecoil = 1.0f; //反動の初期値
    [SerializeField] int initialAttackNumber = 2; //発射数の初期値

    public int AttackPower { get; private set; }

    public float AttackRange { get; private set; }

    public float AttackSpeed { get; private set; }

    public float AttackRecoil { get; private set; }

    public int AttackNumber { get; private set; }

    private void Awake()
    {
        AttackPower = initialAttackPower;
        AttackRange = initialAttackRange;
        AttackSpeed = initialAttackSpeed;
        AttackRecoil = initialAttackRecoil;
        AttackNumber = initialAttackNumber;
    }

    /// <summary>
    /// 攻撃力を加算する処理
    /// <summary>
    /// <param name="power">加算する攻撃力<param>
    public void IncreaseAttackPower(int power)
    {
        AttackPower = Mathf.Min(AttackPower + power, 448);
    }

    /// <summary>
    /// 攻撃範囲を加算する処理
    /// <summary>
    /// <param name="range">加算する攻撃範囲<param>
    public void IncreaseAttackRange(float range)
    {
        AttackRange = Mathf.Min(AttackRange + range, 26);
    }

    /// <summary>
    ///  移動速度を加算する処理
    /// <summary>
    /// <param name="speed">加算する移動速度<param>
    public void IncreaseAttackSpeed(float speed)
    {
        AttackSpeed = Mathf.Min(AttackSpeed + speed, 2.0f);
    }

    /// <summary>
    /// 反動を減算する処理
    /// <summary>
    /// <param name="recoil">減算する反動<param>
    public void IncreaseAttackRecoil(float recoil)
    {
        AttackRecoil = Mathf.Max(AttackRecoil - recoil, 0);
    }

    /// <summary>
    /// 発射数を加算する処理
    /// <summary>
    /// <param name="number">加算する発射数<param>
    public void IncreaseAttackNumber(int number)
    {
        AttackNumber = Mathf.Min(AttackNumber + number, 10);
    }
}
