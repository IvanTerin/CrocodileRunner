using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveTransform : MonoBehaviour
{
    [SerializeField] float _speed = 3f;
    [SerializeField] float _rotationSensetivity = 10f;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float r = Input.GetAxisRaw("Mouse X");

        Vector3 offset = new Vector3(h, 0, v) * _speed * Time.deltaTime;
        transform.Translate(offset);
        transform.Rotate(0f, r * _rotationSensetivity, 0f);
    }
}

