using UnityEngine;

public class Collision_damage : MonoBehaviour
{
    private GameObject _player;
    private Player_health _health;
    private float _collisiontimer;
    public float _collisiontime;
   
    public void Update()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _health = _player.GetComponent<Player_health>();
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _health.Take_damage();
        }
    }
    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _collisiontimer = 0;
        }
    }
    public void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _collisiontimer += Time.deltaTime;
            if (_collisiontimer > _collisiontime)
            {
                _health.Take_damage();
                _collisiontimer = 0;
            }
        }
    }

}
