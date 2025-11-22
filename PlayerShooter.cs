using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate = 0.5f; // ✅ DEFAULT: 0.5s DELAY (2 peluru/detik)
    public int damage = 10;

    private int bulletCount = 1;
    private float fireTimer;
    private float originalFireRate;
    private float fireRateBoostEndTime = 0f;

    void Start()
    {
        originalFireRate = fireRate;
    }

    void Update()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer >= 1f / fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }

        if (Time.time >= fireRateBoostEndTime && fireRate != originalFireRate)
        {
            fireRate = originalFireRate;
            Debug.Log("Fire rate boost ended");
        }

        UpdateBulletCountFromLevelSystem();
    }

    void UpdateBulletCountFromLevelSystem()
    {
        LevelSystem levelSystem = FindObjectOfType<LevelSystem>();
        if (levelSystem != null)
        {
            bulletCount = levelSystem.bulletStack;
        }
    }

    public void UpdateBulletCount(int newCount)
    {
        bulletCount = newCount;
        Debug.Log($"Bullet count updated to: {bulletCount}");
    }

    // ✅ METHOD BARU: UPDATE FIRE RATE BERDASARKAN MULTIPLIER
    public void IncreaseFireRate(float multiplier)
    {
        // ✅ HITUNG FIRE RATE BARU: original / multiplier
        float newFireRate = originalFireRate / multiplier;

        // ✅ BATASI MINIMAL FIRE RATE 0.05s (20 peluru/detik - SUDAH BRUTAL)
        fireRate = Mathf.Max(newFireRate, 0.05f);

        Debug.Log($"🔫 Fire Rate Updated: {fireRate:F3}s delay (Multiplier: {multiplier:F1}x)");
    }

    void Shoot()
    {
        GameObject nearestEnemy = FindNearestEnemy();

        // JIKA BULLET COUNT = 1 → TEMBAK KE MUSUH TERDEKAT
        if (bulletCount == 1)
        {
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            bulletScript.damage = damage;

            if (nearestEnemy != null)
            {
                bulletScript.SetTarget(nearestEnemy.transform);
            }
            else
            {
                bulletScript.SetTarget(null);
            }
        }
        // JIKA BULLET COUNT > 1 → SPREAD PATTERN MENGARAH KE MUSUH
        else
        {
            Vector2 baseDirection;

            // TENTUKAN ARAH DASAR BERDASARKAN MUSUH TERDEKAT
            if (nearestEnemy != null)
            {
                // Arah ke musuh terdekat
                baseDirection = (nearestEnemy.transform.position - transform.position).normalized;
            }
            else
            {
                // Jika tidak ada musuh, tembak ke atas
                baseDirection = Vector2.up;
            }

            for (int i = 0; i < bulletCount; i++)
            {
                GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                Bullet bulletScript = bullet.GetComponent<Bullet>();
                bulletScript.damage = damage;

                // Hitung spread angle
                float totalSpread = Mathf.Min(60f, 10f + (bulletCount * 5f)); // Spread lebih kecil
                float angleStep = totalSpread / (bulletCount - 1);
                float currentAngle = -totalSpread / 2 + (angleStep * i);

                // Rotasi direction berdasarkan arah ke musuh
                Vector2 spreadDirection = Quaternion.Euler(0, 0, currentAngle) * baseDirection;

                bulletScript.SetDirection(spreadDirection);

                Debug.Log($"Bullet {i + 1} direction: {spreadDirection} (angle: {currentAngle})");
            }
        }

        Debug.Log($"SHOOTING: {bulletCount} bullets towards nearest enemy");
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearest = enemy;
            }
        }
        return nearest;
    }

    // ✅ METHOD LAMA (KEEP FOR COMPATIBILITY)
    public void IncreaseFireRate(float boostPercentage, float duration)
    {
        fireRate = originalFireRate * (1f + boostPercentage);
        fireRateBoostEndTime = Time.time + duration;
        Debug.Log($"⚡ Fire Rate Increased! Rate: {fireRate} for {duration} seconds");
    }

    public void AddExp(int expAmount)
    {
        LevelSystem levelSystem = FindObjectOfType<LevelSystem>();
        if (levelSystem != null)
        {
            levelSystem.AddExp(expAmount);
        }
    }
}