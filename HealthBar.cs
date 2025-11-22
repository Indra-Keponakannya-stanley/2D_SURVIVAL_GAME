using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public PlayerMovement player;
    public Image healthBarFill;

    void Update()
    {
        if (player != null && healthBarFill != null)
        {
            float healthPercent = (float)player.currentHealth / player.maxHealth;
            healthBarFill.fillAmount = healthPercent;

            if (healthPercent > 0.6f)
                healthBarFill.color = Color.green;
            else if (healthPercent > 0.3f)
                healthBarFill.color = Color.yellow;
            else
                healthBarFill.color = Color.red;
        }
    }
}