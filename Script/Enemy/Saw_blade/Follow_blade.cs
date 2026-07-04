using UnityEngine;
using System.Collections;
public class Follow_blade : MonoBehaviour
{
    public float _speed;
    public int _start;
    public Transform[] points;
    public int i;
    public bool _canrun;
    private GameObject _player;
    private Rigidbody2D _rb;
    void Start()
    {
         _canrun = false;
        transform.position = points[_start].position;
    }
    public void Update()
    {
        if (_canrun)
        {
        if (Vector2.Distance(transform.position, points[i].position) < 0.02f)
        {
            i++;
            if (i == points.Length)
            {
                i = 0;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, _speed * Time.deltaTime);
         }
    }
  
    
    public void Reset()
    {
        _canrun = false;    
        i = 0;
        transform.position = points[_start].position;
    }

}
