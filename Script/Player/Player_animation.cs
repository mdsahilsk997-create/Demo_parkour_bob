using UnityEngine;

public class Player_animation : MonoBehaviour
{
    public Animator _anim;
    public Player_movement _move;
  //  public Player_health _health;
    public Player_walljump _walljump;
    public Player_wallslideup _wallslideup;

    public void Update()
    {
       if(_move._grounded && (_move._rb.linearVelocity.x>0.1f || _move._rb.linearVelocity.x < 0.1f))
        {
            _anim.SetBool("Run",true);  
        }
        else
        {
            _anim.SetBool("Run", false);
        }

      
    }
}
