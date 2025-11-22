using UnityEngine;
using TMPro;

public class LevelSystem : MonoBehaviour
{
    public int currentLevel = 1;
    public int currentExp = 0;
    public int expToNextLevel = 50;
    public GameObject levelUpPanel;
    public TMP_Text levelText;

    // ✅ SYSTEM BULLET STACK BARU
    public int bulletStack = 1;
    public int maxBulletStack = 10;

    // ✅ STATS VARIABLES
    public float fireRateMultiplier = 1f;
    public float damageMultiplier = 1f;
    public float moveSpeedMultiplier = 1f;

    // ✅ BATASAN MAX STATS
    public float maxFireRateMultiplier = 5f;
    public float maxDamageMultiplier = 10f;
    public float maxMoveSpeedMultiplier = 5f;

    // ✅ UI REFERENCES
    public TMP_Text bulletStatText;
    public TMP_Text fireRateStatText;
    public TMP_Text damageStatText;
    public TMP_Text moveSpeedStatText;
    public GameObject statsPanel;

    private bool canLevelUp = true;

    void Start()
    {
        InitializeUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && canLevelUp)
        {
            AddExp(expToNextLevel);
        }

        UpdateUI();
        UpdateStatsUI();
    }

    void InitializeUI()
    {
        Debug.Log("🔄 Initializing Level System UI...");

        if (bulletStatText == null)
            bulletStatText = GameObject.Find("BulletStatText")?.GetComponent<TMP_Text>();
        if (fireRateStatText == null)
            fireRateStatText = GameObject.Find("FireRateStatText")?.GetComponent<TMP_Text>();
        if (damageStatText == null)
            damageStatText = GameObject.Find("DamageStatText")?.GetComponent<TMP_Text>();
        if (moveSpeedStatText == null)
            moveSpeedStatText = GameObject.Find("MoveSpeedStatText")?.GetComponent<TMP_Text>();

        UpdateStatsUI();
        Debug.Log("✅ Level System UI Initialized");
    }

    void UpdateUI()
    {
        if (levelText != null)
            levelText.text = "LVL: " + currentLevel;
        else
            Debug.LogWarning("⚠️ levelText reference is missing!");
    }

    void UpdateStatsUI()
    {
        try
        {
            if (bulletStatText != null)
                bulletStatText.text = $"BULLETS: {bulletStack}";
            else
                Debug.LogError("❌ bulletStatText is NULL!");

            if (fireRateStatText != null)
                fireRateStatText.text = $"FIRE RATE: {fireRateMultiplier:F1}x";
            else
                Debug.LogError("❌ fireRateStatText is NULL!");

            if (damageStatText != null)
                damageStatText.text = $"DAMAGE: {damageMultiplier:F1}x";
            else
                Debug.LogError("❌ damageStatText is NULL!");

            if (moveSpeedStatText != null)
                moveSpeedStatText.text = $"MOVE SPEED: {moveSpeedMultiplier:F1}x";
            else
                Debug.LogError("❌ moveSpeedStatText is NULL!");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"💥 Error in UpdateStatsUI: {e.Message}");
        }
    }

    public void ToggleStatsPanel()
    {
        if (statsPanel != null)
        {
            statsPanel.SetActive(!statsPanel.activeInHierarchy);
            UpdateStatsUI();
        }
    }

    public void AddExp(int expAmount)
    {
        currentExp += expAmount;
        if (currentExp >= expToNextLevel && canLevelUp)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        canLevelUp = false;
        currentLevel++;
        currentExp = 0;
        expToNextLevel *= 2;
        UpdateUI();
        ShowLevelUpPanel();
        Invoke("ResetLevelUpCooldown", 0.5f);
    }

    void ResetLevelUpCooldown()
    {
        canLevelUp = true;
    }

    public void ShowLevelUpPanel()
    {
        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    // ✅ SKILL 1: +1 BULLET
    public void SelectAddBullet()
    {
        Debug.Log("🎯 Add Bullet button clicked!");

        if (bulletStack < maxBulletStack)
        {
            bulletStack++;
            Debug.Log($"🎯 +1 BULLET! Total: {bulletStack} bullets");
        }
        else
        {
            Debug.Log($"🎯 MAX BULLETS REACHED: {bulletStack}/{maxBulletStack}");
        }

        UpdateStatsUI();

        PlayerShooter playerShooter = FindObjectOfType<PlayerShooter>();
        if (playerShooter != null)
        {
            playerShooter.UpdateBulletCount(bulletStack);
            Debug.Log("✅ PlayerShooter found and updated!");
        }
        else
        {
            Debug.LogError("❌ PlayerShooter not found in scene!");
        }

        OnSkillSelected();
    }

    // ✅ SKILL 2: FIRE RATE BOOST
    public void SelectFireRate()
    {
        float previousMultiplier = fireRateMultiplier;

        if (fireRateMultiplier < maxFireRateMultiplier)
        {
            fireRateMultiplier *= 1.5f;
            fireRateMultiplier = Mathf.Min(fireRateMultiplier, maxFireRateMultiplier);
        }

        Debug.Log($"⚡ FIRE RATE: {previousMultiplier:F1}x → {fireRateMultiplier:F1}x");

        UpdateStatsUI();

        PlayerShooter playerShooter = FindObjectOfType<PlayerShooter>();
        if (playerShooter != null)
        {
            playerShooter.IncreaseFireRate(fireRateMultiplier);
        }

        OnSkillSelected();
    }

    // ✅ SKILL 3: MOVE SPEED - DIPERBAIKI
    public void SelectMoveSpeed()
    {
        float previousMultiplier = moveSpeedMultiplier;

        // ✅ BATASI MOVE SPEED MULTIPLIER
        if (moveSpeedMultiplier < maxMoveSpeedMultiplier)
        {
            moveSpeedMultiplier *= 1.5f;
            moveSpeedMultiplier = Mathf.Min(moveSpeedMultiplier, maxMoveSpeedMultiplier);
        }

        Debug.Log($"🏃 MOVE SPEED: {previousMultiplier:F1}x → {moveSpeedMultiplier:F1}x");

        // Update UI
        UpdateStatsUI();

        PlayerMovement player = FindObjectOfType<PlayerMovement>();
        if (player != null)
        {
            // ✅ PANGGIL METHOD YANG BARU DENGAN 1 PARAMETER
            player.IncreaseMoveSpeed(moveSpeedMultiplier);
        }

        OnSkillSelected();
    }

    public void OnSkillSelected()
    {
        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(false);
            Time.timeScale = 1f;
        }

        UpdateStatsUI();
    }

    // ✅ DEBUG METHOD UNTUK TESTING
    [ContextMenu("Debug Add Bullet")]
    public void DebugAddBullet()
    {
        SelectAddBullet();
    }

    [ContextMenu("Check UI References")]
    public void CheckUIReferences()
    {
        Debug.Log("🔍 Checking UI References:");
        Debug.Log($"bulletStatText: {bulletStatText != null}");
        Debug.Log($"fireRateStatText: {fireRateStatText != null}");
        Debug.Log($"damageStatText: {damageStatText != null}");
        Debug.Log($"moveSpeedStatText: {moveSpeedStatText != null}");
        Debug.Log($"Current Bullet Stack: {bulletStack}");
    }

    // ✅ METHOD UNTUK FIX STATS YANG BROKEN
    [ContextMenu("Fix Broken Stats")]
    public void FixBrokenStats()
    {
        if (fireRateMultiplier > maxFireRateMultiplier)
        {
            fireRateMultiplier = maxFireRateMultiplier;
            Debug.Log($"🛠️ Fixed fire rate: {fireRateMultiplier:F1}x");
        }

        if (moveSpeedMultiplier > maxMoveSpeedMultiplier)
        {
            moveSpeedMultiplier = maxMoveSpeedMultiplier;
            Debug.Log($"🛠️ Fixed move speed: {moveSpeedMultiplier:F1}x");
        }

        UpdateStatsUI();
    }
}