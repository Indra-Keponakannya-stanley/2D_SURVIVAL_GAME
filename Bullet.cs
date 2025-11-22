using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 10;
    private Vector2 direction;

    // METHOD UNTUK SET DIRECTION LANGSUNG (UNTUK SPREAD PATTERN)
    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    // METHOD UNTUK SET TARGET MUSUH (UNTUK SINGLE BULLET)
    public void SetTarget(Transform enemyTarget)
    {
        if (enemyTarget != null)
        {
            direction = (enemyTarget.position - transform.position).normalized;
        }
        else
        {
            // Jika tidak ada musuh, tembak ke arah random
            direction = Random.insideUnitCircle.normalized;
        }
    }

    void Update()
    {
        // Gerakkan bullet
        transform.Translate(direction * speed * Time.deltaTime);

        // Hancurkan bullet jika keluar layar
        if (!GetComponent<Renderer>().isVisible)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                Debug.Log("Bullet hit enemy!");
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}