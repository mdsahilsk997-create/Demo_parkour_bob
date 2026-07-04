using UnityEngine;

public class Broken_glass : MonoBehaviour
{
    public float _force;
    public Rigidbody2D _rb;
    void Start()
    {
        Vector2 _dropdirection = new Vector2(Random.Range(2, -2), Random.Range(2, -2));
        _rb.AddForce(_dropdirection * _force, ForceMode2D.Impulse);
        Destroy(this.gameObject, 4);
    }
}
