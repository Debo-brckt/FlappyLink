using System;
using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    private Rigidbody2D _rbPlayer;
    [SerializeField] private GameManagerScript gameManagerScript;

    void Start()
    {
        _rbPlayer = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            _rbPlayer.linearVelocityY = 2.0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D colliderInfo)
    {
        gameManagerScript.EndGame();
    }
}
