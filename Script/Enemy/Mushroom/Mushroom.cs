using UnityEngine;
using System.Collections;
public class Mushroom : MonoBehaviour
{
    private GameObject _player;
    private Player_movement _move;
    private Player_health _health;
    public ParticleSystem _effect;
    public Animator _anim;
    void Update()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _move = _player.GetComponent<Player_movement>();
        _health = _player.GetComponent<Player_health>();    
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Switch_on();
        }
    }
  
    public void Switch_on()
    {
        if (_move._can_break_glass)
        {
          //  Sfx_manager.Instance.PlayMusic("Enemy_punch");
            _effect.Play();
            _anim.SetTrigger("Hit");
            StartCoroutine(Restart());
            return;
        }
        if (!_move._can_break_glass)
        {
            _health.Take_damage();  
        }
          
    }

    IEnumerator Restart()
    {
        Time.timeScale = 0.2f;

        yield return new WaitForSecondsRealtime(0.5f);

        Time.timeScale = 1f;
        yield return new WaitForSecondsRealtime(0.2f);
      this.gameObject.SetActive(false);
    }
}
