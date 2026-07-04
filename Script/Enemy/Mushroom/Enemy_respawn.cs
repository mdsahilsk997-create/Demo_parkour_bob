using UnityEngine;

public class Enemy_respawn : MonoBehaviour
{
    public GameObject[] _enemy;

    public void EnemyRespawn()
    {
        for (int i = 0; i < _enemy.Length; i++)
        {
            _enemy[i].SetActive(true);
        }
    }
}
