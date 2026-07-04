using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ui_canvas : MonoBehaviour
{
    public GameObject _setting;
    public GameObject _pause;
    public GameObject _tutorial;
    public TextMeshProUGUI _text;
    public Save_system _save_system;

    public void Start()
    {
        _tutorial.SetActive(true);
        Time.timeScale = 0;
    }
    public void Update()
    {
      _text.text=_save_system._num.ToString();
    }
    public void Tutorial()
    {
        Time.timeScale = 1;
        _tutorial.SetActive(false);
    }
    public void Setting()
    {
        _pause.SetActive(true);
        Time.timeScale = 0;
    }
    public void Resume()
    {
        Time.timeScale = 1;
        _pause.SetActive(false);
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Scene_01");
    }

    public void Menu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Scene_menu");
    }
}
