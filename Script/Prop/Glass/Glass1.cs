using UnityEngine;
using System.Collections;
public class Glass1 : MonoBehaviour
{
    private GameObject _player;
    private Player_movement _move;
    public GameObject[] _glass_piece;

    public void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _move = _player.GetComponent<Player_movement>();
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (_move._can_break_glass2)
            {
                StartCoroutine(Break_glass());
            }
        }
    }
    public IEnumerator Break_glass()
    {
       // Sfx_manager.Instance.PlayMusic("Broken_glass");
        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < _glass_piece.Length; i++)
        {
            Instantiate(_glass_piece[i], this.transform.position, Quaternion.identity);
        }
        this.gameObject.SetActive(false);
    }
}
