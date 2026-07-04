using UnityEngine;

public class Fan : MonoBehaviour
{
    private float _rotatetimer;
    public float _rotatetime;
    private float _rotation;
    private float _rot;
    private Vector2 _direction;
    private GameObject _player;
    private Player_health _health;
  
    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _health = _player.GetComponent<Player_health>();
        _rotatetimer = 0;
        _rotation = 0;

    }

    void Update()
    {
        _rotatetimer += Time.deltaTime;
        if (_rotatetimer > _rotatetime)
        {
            transform.Rotate(0, (_rotation - 35),0);
            _rotatetimer = 0;
        }
    }
  
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _health.Take_damage();
        }
    }
}
