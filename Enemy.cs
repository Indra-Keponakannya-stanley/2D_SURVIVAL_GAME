using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 30;
    public int damage = 10;
    public int expValue = 5;
    public float moveSpeed = 3f;

    private int currentHealth;
    private Transform player;

    void OnEnable()
    {
        ResetEnemy();
    }

    public void ResetEnemy()
    {
        currentHealth = maxHealth;
        player = GameObject.FindWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player != null)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        // ✅ PERBAIKAN: Panggil LevelSystem langsung, bukan PlayerShooter
        LevelSystem levelSystem = FindObjectOfType<LevelSystem>();
        if (levelSystem != null)
        {
            levelSystem.AddExp(expValue);
        }

        EnemyPool.Instance.ReturnEnemy(this.gameObject);
        FindObjectOfType<EnemySpawner>()?.EnemyDied();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement playerMovement = collision.gameObject.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.TakeDamage(damage);
            }
        }
    }
}