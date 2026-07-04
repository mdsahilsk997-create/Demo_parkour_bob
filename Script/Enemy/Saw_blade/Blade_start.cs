using UnityEngine;

public class Blade_start : MonoBehaviour
{
    public Follow_blade _follow_blade;

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _follow_blade._canrun = true;
        }
    }

}
