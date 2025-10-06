using UnityEngine;

public class Computer : Paddle
{
    public Rigidbody2D ball;
    private void FixedUpdate()
    {
        if (ball.linearVelocity.x > 0.0f)
        {
            if (ball.position.y > transform.position.y)
                _rigid.AddForce(Vector2.up * speed);
            else if (ball.position.y < transform.position.y)
                _rigid.AddForce(Vector2.down * speed);
        }
        else
        {
            if (transform.position.y > 0.0f)
                _rigid.AddForce(Vector2.down * speed);
            else if (transform.position.y < 0.0f)
                _rigid.AddForce(Vector2.up * speed);
        }
    }
}

