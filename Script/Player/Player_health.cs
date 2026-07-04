using UnityEngine;
using System.Collections;
public class Player_health : MonoBehaviour
{
    public Player_movement _move;
    public GameObject _save_pos;
    public GameObject _gameobject;
    private Dirt_respawn _dirt_respawn;
    private Mirror_respawn _mirror_respawn;
    private Enemy_respawn _enemy_respawn;
   
 
    public void Start()
    {
      
        _dirt_respawn = GameObject.FindGameObjectWithTag("Dirt").GetComponent<Dirt_respawn>();
        _mirror_respawn = GameObject.FindGameObjectWithTag("Glass").GetComponent<Mirror_respawn>();
        _enemy_respawn = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy_respawn>();
    
     
    }
    public void Update()
    {
        Spike();
    }

    public void Take_damage()
    {
      
        StartCoroutine(Damage_flash());
        StartCoroutine(Damage());
    }

    public IEnumerator Damage()
    {
            //  Sfx_manager.Instance.PlayMusic("Player_hurt");
            _move._can_run = false;
            _move._rb.gravityScale = 0.1f;
            yield return new WaitForSeconds(0.5f);
            transform.position = _save_pos.transform.position;
            if (!_move._isfacingright)
            {
                _move._isfacingright = true;
                Vector3 localscale = transform.localScale;
                localscale.x *= -1f;
                transform.localScale = localscale;
            }
            yield return new WaitForSeconds(0.5f);
            _dirt_respawn.DirtRespawn();
            _mirror_respawn.MirrorRespawn();
            _enemy_respawn.EnemyRespawn();
            _move._can_run = true;
            _move._rb.gravityScale = 5f;
            yield return new WaitForSeconds(0.5f);
           
    
    }



    public IEnumerator Damage_flash()
    {
        for (int i = 0; i < 5; i++)
        {
           _gameobject.GetComponent<SpriteRenderer>().color = Color.black;
          
           yield return new WaitForSeconds(0.1f);
          
           _gameobject.GetComponent<SpriteRenderer>().color = Color.white;
          
        }

    }

    public void Spike()
    {
        if (_move._spiketimer >= _move._spiketime)
        {
            _move._is_spike = false;
            Take_damage();
            _move._spiketimer = 0;
        }
    }
}
