using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public float speed = 3f;
    private int direction = 1;
    private bool stunned = false;

    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (stunned) return;

        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);
    }

    public void SetDirection(int dir)
    {
        direction = dir;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * dir;
        transform.localScale = scale;
    }

    public void Stun(bool state)
    {
        stunned = state;

        if (state)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void ChangeDirection()
    {
        direction *= -1;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (stunned) return; // ← evita bugs durante POW

        if (other.CompareTag("TurnPoint"))
        {
            ChangeDirection();
        }

        if (other.CompareTag("DeathPoint"))
        {
            ScoreManager.Instance.AddScore(1); // ← suma 1 punto
            Destroy(gameObject);
        }

    }
}
