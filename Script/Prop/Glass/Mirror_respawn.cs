using UnityEngine;

public class Mirror_respawn : MonoBehaviour
{
    public GameObject[] _mirror;

    public void MirrorRespawn()
    {
        for (int i = 0; i < _mirror.Length; i++)
        {
            _mirror[i].SetActive(true);
        }
    }
}
