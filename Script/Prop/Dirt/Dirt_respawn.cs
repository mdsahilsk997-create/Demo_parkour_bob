using UnityEngine;

public class Dirt_respawn : MonoBehaviour
{
    public GameObject[] _dirt;

    public void DirtRespawn()
    {
        for (int i = 0; i < _dirt.Length; i++)
        {
            _dirt[i].SetActive(true);
        }
    }
}
