using UnityEngine;

public class Respawn_point : MonoBehaviour
{
    private GameObject _Player;
    private Player_health _health;

  
    public void Update()
    {
        _Player = GameObject.FindGameObjectWithTag("Player");
        _health = _Player.GetComponent<Player_health>();
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _health._save_pos.transform.position = this.transform.position;
        }
    }
}
