using System.Collections;
using UnityEngine;

public class Frog : MonoBehaviour
{
    public Animator _anim;
    public Rigidbody2D _rb;
    public float _speed;
    public float _jumptimer;
    public float _jumptime;
    public bool _isgrounded;

    public void Update()
    {
        if (_isgrounded)
        {
            _jumptimer += Time.deltaTime;

        }

        if (_jumptimer >= _jumptime)
        {
            _anim.SetTrigger("Jump");
            _jumptimer = 0;
        }
    }
    public IEnumerator Jump()
    {
        _rb.AddForce(transform.up * _speed , ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.1f);
        _rb.AddForce(transform.right * _speed * transform.localScale.x, ForceMode2D.Impulse);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isgrounded = true;
            Vector3 localscale = transform.localScale;
            localscale.x *= -1f;
            transform.localScale = localscale;
        }
    }
    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isgrounded=false;
        }
    }
}
