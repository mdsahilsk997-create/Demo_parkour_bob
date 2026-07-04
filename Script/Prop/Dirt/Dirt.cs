using UnityEngine;
using System.Collections;
public class Dirt : MonoBehaviour
{
    public Animator _anim;
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Vanish());
        }
        if (collision.gameObject.CompareTag("Saw"))
        {
            Debug.Log("Ok");
            StartCoroutine(Vanish());
        }
    }

    public IEnumerator Vanish()
    {
        _anim.SetBool("Vanish", true);
        yield return new WaitForSeconds(0.6f);
        this.gameObject.SetActive(false);  
    }

}
