using UnityEngine;

public class Save_system : MonoBehaviour
{
    public int _num;
    public bool _is_world2_open;
    public void Start()
    {
        Load_data();
    }
    public void Save_data()
    {
        PlayerPrefs.SetInt("_num", _num);
        PlayerPrefs.SetInt("_is_world2_open", _is_world2_open ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void Load_data()
    {
        _num = PlayerPrefs.GetInt("_num", 0);
        _is_world2_open = PlayerPrefs.GetInt("_is_world2_open", 0) == 1;
    }
}