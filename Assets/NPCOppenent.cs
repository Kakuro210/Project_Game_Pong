using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class NPCOppenent : MonoBehaviour
{
    PongBall ball;
    Vector3 ballPosition;
    Rigidbody2D rb;
    [SerializeField] float minSpeed = 0.5f;
    [SerializeField] float maxSpeed = 5f;
    float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ball = FindObjectOfType<PongBall>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
            if (ball == null)
            {
                ball = GameObject.FindObjectOfType<PongBall>();
            }
    }

    void FixedUpdate(){
        speed = Random.Range(minSpeed, maxSpeed);
        if (ball != null) {
            ballPosition = ball.transform.position;

            rb.transform.position = Vector3.Lerp(transform.position,
            new Vector3(transform.position.x, ballPosition.y, 0),
            Time.fixedDeltaTime * speed);
        }
    }
}
