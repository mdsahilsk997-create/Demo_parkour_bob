using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu_management : MonoBehaviour
{
    public GameObject _tutorial;
    public GameObject _worlds;
    public Save_system _save_system;
    public TextMeshProUGUI _text;
    public TextMeshProUGUI _coin;
    public void Update()
    {
        _coin.text=_save_system._num.ToString();

        if (_save_system._is_world2_open)
        {
            _text.text = "Play";
        }
        if (!_save_system._is_world2_open)
        {
            _text.text = "Buy For 100 Gold";
        }
    }
    public void Start_button()
    {
       _worlds.SetActive(true);
    }
   public void World_01()
    {
        SceneManager.LoadScene("Scene_01");
    }
  
    public void World_02()
    {
        if (!_save_system._is_world2_open)
        {
            if (_save_system._num >= 100)
            {
                _save_system._num -= 100;
                _save_system._is_world2_open = true;
                _save_system.Save_data();
                SceneManager.LoadScene("Scene_02");
                return;
            }
            else
            {
                return;
            }
        }

        if (_save_system._is_world2_open)
        {
            SceneManager.LoadScene("Scene_02");
            return;
        }

    }
}
