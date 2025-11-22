using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public int maxHealth = 100;
    public int currentHealth;

    private float originalMoveSpeed;
    private float speedBoostEndTime = 0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalMoveSpeed = moveSpeed;
        currentHealth = maxHealth; // Set health awal
    }

    void Update()
    {
        // Movement input
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(moveX, moveY).normalized;
        rb.velocity = movement * moveSpeed;

        // Reset speed boost jika waktu habis
        if (Time.time >= speedBoostEndTime && moveSpeed != originalMoveSpeed)
        {
            moveSpeed = originalMoveSpeed;
            Debug.Log("Speed boost ended");
        }
    }

    // ✅ METHOD UNTUK SYSTEM MULTIPLIER (PERMANENT BOOST) - HANYA INI YANG DISIMPAN
    public void IncreaseMoveSpeed(float multiplier)
    {
        moveSpeed = originalMoveSpeed * multiplier;
        Debug.Log($"🏃 Move Speed Updated: {moveSpeed:F1} (Multiplier: {multiplier:F1}x)");
    }

    // ✅ FUNCTION UNTUK MENERIMA DAMAGE
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"Player took {damage} damage! Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");

        // Panggil Game Over
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.GameOver();
        }
        else
        {
            // Fallback jika GameManager tidak ada
            Debug.LogError("GameManager not found!");
            Time.timeScale = 0f;
        }
    }
}