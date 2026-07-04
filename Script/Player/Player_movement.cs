using System.Collections;
using System.Net.Security;
using UnityEngine;
using UnityEngine.UIElements;

public class Player_movement : MonoBehaviour
{
    public Player_walljump _Walljump;
    public Player_wallslideup _wallslideup;
    public bool _can_run;
    public bool _fan_up;
    public bool _fan_down;
    public bool _fan_right;
    public bool _fan_left;
    public float _fan_up_speed;
    public float _fan_right_speed;
    public float _fan_left_speed;
    public bool _grounded;
    public bool _canjump;
    public bool _can_airdash;
    public bool _can_walljump;
    public bool _can_slideup;
    public bool _can_slidedown;
    public bool _can_downdash;
    public bool _shrink;

    public Rigidbody2D _rb;
    public bool _isfacingright;
    public float _speed;
    public float _jumppower;
    public float _airdashpower;
    public float _downdashpower;
    public float _downdashpower2;

    public float _air_dash_timer;
    public float _air_dash_time;

    public float _down_dash_timer;
    public float _down_dash_time;

    public Animator _anim;

    public float _walljump_timer;
    public float _walljump_time;

    public float _wallslideup_timer;
    public float _wallslideup_time;

    public float _angledash_timer;
    public float _angledash_time;

    public float _srinktimer;
    public float _srinktime=1;

    public float _spiketimer;
    public float _spiketime;
    public bool _is_spike;

    public bool _can_break_glass;
    public bool _can_break_glass2;


    public GameObject ghostPrefab;
    public float spawnRate = 0.05f;
    public float ghostLifetime = 0.3f;

    private bool isDashing;
    void Start()
    {
        _can_run = true;
        _fan_up = false;
        _fan_down = false;
        _fan_right = false;
        _fan_left = false;
        _can_airdash = false;
        _isfacingright = true;
        _canjump = true;
        _can_downdash = true;
        _is_spike = true;
    }

    void Update()
    {
            _down_dash_timer += Time.deltaTime;
            _air_dash_timer += Time.deltaTime;
            _angledash_timer += Time.deltaTime; 
            Move();
            StartCoroutine(Jump());
            Down_dash();
            StartCoroutine(Angle_Dash());
            Down_dash2();
            Shrink();
    }
    public void Move()
    {
        if (_can_run && !_fan_up && !_fan_down && !_fan_right && !_fan_left)
        {
            if (!_Walljump._wallsliding && !_wallslideup._wallsliding)
            {
               _rb.linearVelocity = new Vector2(_speed*transform.localScale.x, _rb.linearVelocity.y);
            }
        }
        if (_can_run && _fan_up && !_fan_down && !_fan_right && !_fan_left)
        {
          
               _rb.linearVelocity = new Vector2(_fan_up_speed * transform.localScale.x, _fan_up_speed*2);
         
        }
        if (_can_run && !_fan_up && _fan_down && !_fan_right && !_fan_left)
        {
          
              _rb.linearVelocity = new Vector2(_fan_up_speed*2 * transform.localScale.x,- _fan_up_speed * 2);
           
        }
        if (_can_run && !_fan_up && !_fan_down && _fan_right && !_fan_left)
        {
           
              _rb.linearVelocity = new Vector2(_fan_right_speed, _rb.linearVelocity.y);
           
        }
        if (_can_run && !_fan_up && !_fan_down && !_fan_right && _fan_left)
        {

            if (_isfacingright)
            {
                _rb.linearVelocity = new Vector2(_fan_left_speed * -1, _rb.linearVelocity.y);
            }
            if (!_isfacingright)
            {
                _rb.linearVelocity = new Vector2(_fan_left_speed * -1 * 10, _rb.linearVelocity.y);
            }
        }
    }

    public IEnumerator Jump()
    {
        if (_canjump)
        {
            if (Input.GetKeyDown(KeyCode.Space) && !_Walljump._wallsliding && !_wallslideup._wallsliding)
            {
                if (_grounded)
                {
                    _shrink = false;
                    _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumppower);
                    _can_airdash = true;
                }
                if (!_grounded && _can_airdash )
                {
                    if (_air_dash_timer >= _air_dash_time)
                    {
                        StartDash();
                        _can_break_glass = true;
                        _can_run = false;
                        _rb.gravityScale = 0.1f;
                        _rb.linearVelocity = new Vector2(_airdashpower * transform.localScale.x, _rb.linearVelocity.y);
                        yield return new WaitForSeconds(0.3f);
                        StopDash();
                        _can_break_glass=false;
                        _rb.gravityScale = 5;
                        _can_run = true;
                        _can_airdash = false;
                        _air_dash_time = 0;


                        _walljump_timer = 0;
                        _wallslideup_timer = 0;
                    }
                  
                }
            }
            if (Input.GetKeyDown(KeyCode.Space) && _Walljump._wallsliding && !_wallslideup._wallsliding)
            {
                if (_walljump_timer>=_walljump_time)
                {
                    StartCoroutine(_Walljump.Wall_jumping());
                    _can_airdash = true;
                    _walljump_timer = 0;
                }
               
            }
            if (Input.GetKeyDown(KeyCode.Space) && !_Walljump._wallsliding && _wallslideup._wallsliding)
            {
                if(_wallslideup_timer>=_wallslideup_time)
                {
                    StartCoroutine(_wallslideup.Wall_slideingup());
                    _can_airdash = true;
                    _wallslideup_timer = 0;
                }
              
            }
        }
      
    }

    public void Down_dash()
    {
       if (_can_downdash)
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                    if (_grounded && !_Walljump._wallsliding && !_wallslideup._wallsliding)
                    {
                        _shrink = true;
                       
                    }
            }
        }

     
    }
    public void Down_dash2()
    {
        if (Input.GetKeyUp(KeyCode.Tab))
        {
            _shrink = false;
            _srinktimer = 0;
        }
    }
    public IEnumerator Angle_Dash()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (!_grounded && !_Walljump._wallsliding && !_wallslideup._wallsliding)
            {
                if(_angledash_timer>=_angledash_time)
                {
                    StartDash();
                    _can_break_glass = true;
                    _can_break_glass2 = true;   
                    _can_run = false;
                    _canjump = false;
                    _rb.linearVelocity = new Vector2(_downdashpower2 * 2 * transform.localScale.x, _downdashpower2 * -1);
                    yield return new WaitForSeconds(0.3f);
                    StopDash();
                    _can_break_glass = false;
                    _can_break_glass2 = false;
                    _can_run = true;
                    _canjump = true;
                    _angledash_timer = 0;
                }
            }
        }
          
    }
    public void Shrink()
    {
        if (_shrink)
        {
            _srinktimer += Time.deltaTime;
        }
        if (_srinktimer > _srinktime)
        {
            _shrink= false;
            _srinktimer = 0;
        }
        if (_srinktimer > 0 && _spiketimer < _spiketime)
        {
            _anim.SetBool("Down", true);
        }
        else
        {
            _anim.SetBool("Down", false);
        }
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _grounded = true;
         
        }
       
    }
    public void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike"))
        {
            if (_is_spike)
            {
                _spiketimer += Time.deltaTime;
            }
        }
        if (collision.gameObject.CompareTag("Fan_up"))
        {
         _fan_up = true;    
        }
        if (collision.gameObject.CompareTag("Fan_down"))
        {
            _fan_down = true;
        }
        if (collision.gameObject.CompareTag("Fan_right"))
        {
            _fan_right = true;
        }
        if (collision.gameObject.CompareTag("Fan_left"))
        {
            _fan_left = true;
        }

    }
    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _grounded = false;
        }
        if (collision.gameObject.CompareTag("Spike"))
        {
            _spiketimer = 0;
            _is_spike = true;
        }
        if (collision.gameObject.CompareTag("Fan_up"))
        {
            _fan_up = false;
        }
        if (collision.gameObject.CompareTag("Fan_down"))
        {
            _fan_down = false;
        }
        if (collision.gameObject.CompareTag("Fan_right"))
        {
            _fan_right = false;
        }
        if (collision.gameObject.CompareTag("Fan_left"))
        {
            _fan_left = false;
        }
    }



    public void StartDash()
    {
        if (!isDashing)
            StartCoroutine(DashGhost());
    }

    public void StopDash()
    {
        isDashing = false;
    }

    IEnumerator DashGhost()
    {
        isDashing = true;

        while (isDashing)
        {
            SpawnGhost();
            yield return new WaitForSeconds(spawnRate);
        }
    }

    void SpawnGhost()
    {
        GameObject ghost = Instantiate(ghostPrefab, transform.position, transform.rotation);
        if (!_isfacingright)
        {
            ghost.transform.Rotate(0, 180, 0);
        }
        SpriteRenderer srPlayer = GetComponent<SpriteRenderer>();
        SpriteRenderer srGhost = ghost.GetComponent<SpriteRenderer>();
       
        srGhost.sprite = srPlayer.sprite;
        srGhost.flipX = srPlayer.flipX;

        Destroy(ghost, ghostLifetime);
    }
}
