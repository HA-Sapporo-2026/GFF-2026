using Unity.VisualScripting;
using UnityEngine;

public class ThrowBombers : MonoBehaviour
{
    [SerializeField] GameObject bomb;
    [SerializeField] Transform player;

    [SerializeField]int angle = 5;

    private void Start()
    {
        ThrowBomb();
    }

    public void ThrowBomb()
    {
        for(int i = 0; i < 2; i++)
        {
            angle = Random.Range(0, 8);

            GameObject bomber = Instantiate(
                bomb,
                player.position,
                Quaternion.Euler(0, angle * 45, 0)
            );
        }
    }
}
