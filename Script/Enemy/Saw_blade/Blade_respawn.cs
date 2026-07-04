using UnityEngine;
using System.Collections;
public class Blade_respawn : MonoBehaviour
{
    public Follow_blade[] _follow_blade;

    public void Respawn_blade()
    {
        for (int i = 0; i < _follow_blade.Length; i++)
        {
            _follow_blade[i].Reset();
        }
    }
}
