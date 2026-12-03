using UnityEngine;

public class BombStatus : MonoBehaviour, IWeaponStatus
{
    [SerializeField] int initialAttackPower = 150;  //攻撃力の初期値
    [SerializeField] float initialAttackRange = 8.0f;  //攻撃範囲の初期値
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
}
