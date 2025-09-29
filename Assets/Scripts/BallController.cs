using UnityEngine;

public class BallController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;
    private int bounceCount = 0;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        LaunchBall();
    }

    void LaunchBall()
    {
        rb.velocity = Vector3.forward * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            bounceCount++; //increment per bounce
            speed += 0.25f; //increasing difficulty every successful bounce
            rb.velocity = rb.velocity.normalized * speed;

            //randomizes color each bounce
            GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
        }

        if (collision.gameObject.CompareTag("DeathZone"))
        {
            GameManager.instance.LoseLife();
            LaunchBall();
        }

        if (collision.gameObject.CompareTag("Paddle"))
        {
            float hitPoint = transform.position.x - collision.transform.position.x;
            float paddleWidth = collision.collider.bounds.size.x / 2;

            float normalizedHit = hitPoint / paddleWidth;

            Vector3 currentDir = rb.velocity.normalized;

            Vector3 newDir = new Vector3(normalizedHit, 0, 1).normalized;

            rb.velocity = newDir * speed;
            GameManager.instance.AddScore(1);
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            Vector3 currentVelo = rb.velocity;

            if (Mathf.Abs(currentVelo.y) < 0.5f)
            {
                currentVelo.y = 7f;
            }
            rb.velocity = currentVelo.normalized * speed;

        }
    }
}
