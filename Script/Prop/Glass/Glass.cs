using System.Collections;
using UnityEngine;

public class Glass : MonoBehaviour
{
    private GameObject _player;
    private Player_movement _move;
    public GameObject[] _glass_piece;
    public ParticleSystem _effects;
  
    public void Update()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _move = _player.GetComponent<Player_movement>();
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (_move._can_break_glass)
            {
              
                StartCoroutine(Break_glass());
            }
        }
    }

    public IEnumerator Break_glass()
    {
      //  _effects.Play();
       // Sfx_manager.Instance.PlayMusic("Broken_glass");
        Time.timeScale = 0.2f;

        yield return new WaitForSecondsRealtime(0.1f);

        Time.timeScale = 1f;

        for (int i = 0; i < _glass_piece.Length; i++)
        {
            Instantiate(_glass_piece[i], this.transform.position, Quaternion.identity);
        }
        yield return new WaitForSecondsRealtime(0.2f);
        this.gameObject.SetActive(false);
    }
}
