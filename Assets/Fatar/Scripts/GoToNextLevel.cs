using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoToNextLevel : MonoBehaviour
{
    [SerializeField] float _waitingTime = 1.0f;
    bool _isTriggered = false;

    private void Update()
    {
        if (_isTriggered)
        {
            if (_waitingTime > 0)
            {
                _waitingTime -= Time.deltaTime;
            }
            else
            {
                FindObjectOfType<GameManager>().NextLevel();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        _isTriggered = true;
    }
}
