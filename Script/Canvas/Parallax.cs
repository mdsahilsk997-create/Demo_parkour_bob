using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    private Transform _camera;
    private Vector3 _lastposition;
    public float _speed;
    void Start()
    {
        _camera=Camera.main.transform;
        _lastposition=_camera.transform.position;
    }

    public void LateUpdate()
    {
        Vector3 _deltamove=_camera.transform.position-_lastposition;
        transform.position+=_deltamove*_speed;
        _lastposition= _camera.transform.position;
    }
}
