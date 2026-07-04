using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_wallslideup : MonoBehaviour
{
    public Player_movement _movement;
    public bool _canwalljump;
    public bool _wallsliding;
    public float _wallslidespeed;
    public float _walljumpdirection;
    public Vector2 _walljumppower;
    public GameObject _walljumppoint;
    private BoxCollider2D _collider;
    public LayerMask _walllayer;
    public bool _canflip;
    public float _walltimer;
    public float _walltime;

    public Animator _anim;
    void Start()
    {
        _collider = _walljumppoint.GetComponent<BoxCollider2D>();
        _canflip = true;
    }


    void Update()
    {
        if (_wallsliding)
        {
            _movement._wallslideup_timer += Time.deltaTime;
            _walljumpdirection = -transform.localScale.x;
        }
        if (!_wallsliding)
        {
            _movement._wallslideup_timer =0;
        }
        if (_collider == null)
        {
            return;
        }
        if (Can_wallslideup())
        {
            _canwalljump = true;
        }
        if (!Can_wallslideup())
        {
            _canwalljump = false;
        }
        Wall_slideup();
    }

    public bool Can_wallslideup()
    {
        RaycastHit2D can_walljump = Physics2D.BoxCast(_collider.bounds.center, _collider.bounds.size, 0, Vector2.left, 0, _walllayer);
        return can_walljump.collider != null;
    }
    public void Wall_slideup()
    {
        if (_canwalljump && !_movement._grounded)
        {
            _wallsliding = true;
            _movement._rb.linearVelocity = new Vector2(_movement._rb.linearVelocity.x, Mathf.Clamp(_movement._rb.linearVelocity.y, -_wallslidespeed, float.MaxValue));
            _anim.SetBool("Slideup",true);
        }
        else
        {
            _anim.SetBool("Slideup", false);
            _wallsliding = false;
        }
    }
    public IEnumerator Wall_slideingup()
    {

        if (_wallsliding)
        {
            _movement._can_run = false;
            _movement._can_downdash = false;
            _movement._rb.linearVelocity = new Vector2(_walljumpdirection * _walljumppower.x, _walljumppower.y);
            if (transform.localScale.x != _walljumpdirection)
            {
                _movement._isfacingright = !_movement._isfacingright;
                Vector3 localscale = transform.localScale;
                localscale.x *= -1f;
                transform.localScale = localscale;
            }
            yield return new WaitForSeconds(0.5f);
            _movement._can_run = true;
            _movement._can_downdash = true;
            _canflip = true;


        }

    }
}
