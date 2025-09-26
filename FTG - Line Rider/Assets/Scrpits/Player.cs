using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public delegate void GameOver();
    public delegate void Success();

    public event GameOver OnGameOver;
    public event Success OnSuccess;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Finish"))
        {
            OnSuccess?.Invoke();
        }
    }
    private void OnBecameInvisible()
    {
        OnGameOver?.Invoke();
    }
}
