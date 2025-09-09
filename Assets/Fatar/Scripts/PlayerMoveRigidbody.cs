using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[RequireComponent(typeof(Rigidbody))] //Зависимсть от компонента. Не может существовать без него
public class PlayerMoveRigidbody : MonoBehaviour
{
    //[SerializeField] private Rigidbody _rigidbody;
    private Rigidbody _rigidbody;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _rotationSpeed = 10f;
    private bool _mouseVisible;



    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        //_rigidbody.centerOfMass = new Vector3(0, -1, 0);
    }

    private void FixedUpdate()
    {
        /*if (Input.GetMouseButton(1) && _mouseVisible)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = false;
            Debug.Log("Скрыл");
            _mouseVisible = false;
        }

        if (Input.get(1) && !_mouseVisible)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            Debug.Log("Показал");
            _mouseVisible = true;
        }*/


        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float r = Input.GetAxisRaw("Mouse X");

        Vector3 velocity = new Vector3(h, 0, v) * _speed; // вектор приложения скорости
        velocity.y = _rigidbody.linearVelocity.y; // скорость при падении не обнулялась
        Vector3 worldVelocity = transform.TransformVector(velocity); // из локальных в мировые координаты
        _rigidbody.linearVelocity = worldVelocity;

        _rigidbody.angularVelocity = new Vector3(0f, r * _rotationSpeed, 0f);
    }
}
