using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBehviour : MonoBehaviour
{
    [SerializeField] PlayerMoveRigidbody _playerMoveRigidbody;

    public void Stop()
    {
        _playerMoveRigidbody.enabled = false;
    }

    public void Play()
    {
        _playerMoveRigidbody.enabled = true;
    }
}
