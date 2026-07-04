using UnityEngine;

public class Finish_line : MonoBehaviour
{
    public GameObject _Finish_line;
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _Finish_line.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
