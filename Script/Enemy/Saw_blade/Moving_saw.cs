using UnityEngine;

public class Moving_saw : MonoBehaviour
{
    public float _speed;
    public int _start;
    public Transform[] points;
    private int i;

    void Start()
    {

        transform.position = points[_start].position;
    }
    public void Update()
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
