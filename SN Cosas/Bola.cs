using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Random;

public class Bola : MonoBehaviour
{
    public Rigidbody2D rigidBody2D;
    public float speed = 300;
    private Vector2 velocity;
    Vector2 posicioninicial;

    void Start()
    {
        posicioninicial = transform.position;
        ResetBola();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Morido"))
        {
            FindObjectOfType<Añañin>().PerderVida();
        }
    }
    public void ResetBola()
    {
        transform.position = posicioninicial;
        rigidBody2D.linearVelocity = Vector2.zero;
        velocity.x = Range(-1f, 1f);
        velocity.y = 1;
        rigidBody2D.AddForce(velocity * speed);
    }
}