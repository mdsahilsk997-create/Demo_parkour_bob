using System.Collections;
using UnityEngine;

public class Push : MonoBehaviour
{
    private GameObject _player;
    private Player_movement _move;
    public float _force;
    public bool _canpush;

    public void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _move=_player.GetComponent<Player_movement>();  
        _canpush=false;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _canpush = true;
        }
    }
    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if( _canpush)
            {
                StartCoroutine(Puush());
               
            }
        }
    }
    public IEnumerator Puush()
    {
        _move._can_run = false;
        //_move._rb.linearVelocity = new Vector2(_force * transform.localScale.x, _move._rb.linearVelocity.y);
        _move._rb.AddForce(_player.transform.right*_force,ForceMode2D.Impulse);
        yield return new WaitForSeconds(1.5f);
        _move._can_run = true;
        _canpush = false;
    }
}
