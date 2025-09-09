using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _lerpRate = 10f;

    private void Start()
    {
        transform.parent = null; // Метод открепляет камеру от плеера в котором лежит чтобы таскать вместе, но не связывать
    }

    private void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, _target.position, Time.deltaTime * _lerpRate);
        //transform.rotation = _target.rotation;
        transform.rotation = Quaternion.Lerp(transform.rotation, _target.rotation, Time.deltaTime * _lerpRate);
    }
     
}
