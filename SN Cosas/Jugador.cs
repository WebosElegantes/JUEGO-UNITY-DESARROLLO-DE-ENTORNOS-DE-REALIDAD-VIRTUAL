using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using UnityEngine;

public class Jugador : MonoBehaviour
{

    public Rigidbody2D rigidbody2D;
    private float imputValue;
    public float moveSpeed = 25;
    private Vector2 direction;
    Vector2 posicionInicial;

    private void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        imputValue = Input.GetAxisRaw("Horizontal");
        if (imputValue == 1)
        {
            direction = Vector2.right;
        }
        else if (imputValue == -1)
        {
            direction = Vector2.left;
        }
        else
        {
            direction = Vector2.zero;
        }

        rigidbody2D.AddForce(direction * moveSpeed * Time.deltaTime * 100);
    }
    public void ResetJugador()
    {
        transform.position = posicionInicial;
        rigidbody2D.linearVelocity = Vector2.zero;
    }
}
