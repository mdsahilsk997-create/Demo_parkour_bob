using UnityEngine;

public class Walking_mushroom : MonoBehaviour
{
    public Rigidbody2D _rb;
    public float _speed;
    public float _walktimer;
    public float _walktime;

    public void Update()
    {
        _walktimer += Time.deltaTime;
        _rb.linearVelocity=new Vector2(_speed,_rb.linearVelocity.y);    
        if (_walktimer >= _walktime)
        {
            _speed = _speed * -1;
            Vector3 localscale = transform.localScale;
            localscale.x *= -1f;
            transform.localScale = localscale;
            _walktimer = 0;
        }
    }


}
