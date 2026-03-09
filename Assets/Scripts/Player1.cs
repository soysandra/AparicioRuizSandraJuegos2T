using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Player1 : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public Animator animator;
    public GameObject gameOverPanel;
    public TMP_Text timerText;       // ← Texto del temporizador

    private float timer = 0f;        // ← Tiempo jugado

    InputAction moveAction;
    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        // Actualizar temporizador solo si el juego no está pausado
        if (Time.timeScale > 0f)
        {
            timer += Time.deltaTime;
            timerText.text = "" + timer.ToString("F2");
        }

        if (InputSystem.actions.FindAction("Jump").WasPressedThisFrame())
        {
            rb.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
            animator.SetTrigger("jump");

        }
    }

    private void FixedUpdate()
    {
        float movX = moveAction.ReadValue<Vector2>().x;
        rb.linearVelocity = new Vector2(movX * speed, rb.linearVelocityY);
        animator.SetFloat("movement", movX);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f; // Pausa el juego
        }
    }
}

