using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    public TMP_Text fpsText;
    public TMP_Text pingText;
    public float updateInterval = 0.5f;

    private float accum = 0f;
    private int frames = 0;
    private float timeLeft;
    private float fps = 0f;
    private float basePing = 30f; // ✅ PING YANG LEBIH REALISTIS

    void Start()
    {
        timeLeft = updateInterval;

        // ✅ BATASI FPS AGAR TIDAK 500-1000
        QualitySettings.vSyncCount = 1; // FPS = refresh rate monitor
        // ATAU: Application.targetFrameRate = 60;

        // Jika text tidak diassign, cari otomatis
        if (fpsText == null)
            fpsText = GameObject.Find("FPSText")?.GetComponent<TMP_Text>();
        if (pingText == null)
            pingText = GameObject.Find("PingText")?.GetComponent<TMP_Text>();
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;
        accum += Time.timeScale / Time.deltaTime;
        frames++;

        if (timeLeft <= 0f)
        {
            fps = accum / frames;
            timeLeft = updateInterval;
            accum = 0f;
            frames = 0;

            UpdateDisplay();
        }

        // ✅ TOGGLE DENGAN F3 - DIPINDAH KE SINI
        if (Input.GetKeyDown(KeyCode.F3))
        {
            ToggleVisibility();
        }
    }

    void UpdateDisplay()
    {
        // ✅ BATASI FPS MAX 1000 UNTUK HINDARI ANGKA TIDAK REALISTIS
        float displayFPS = Mathf.Min(fps, 1000f);

        if (fpsText != null)
        {
            string color = displayFPS >= 60 ? "00FF00" :
                          displayFPS >= 30 ? "FFFF00" : "FF0000";

            fpsText.text = $"<color=#{color}>FPS: {displayFPS:0}</color>";
        }

        if (pingText != null)
        {
            // ✅ PING YANG LEBIH REALISTIS (BUKAN RANDOM EKSTRIM)
            float pingVariation = Mathf.Sin(Time.time * 0.5f) * 10f; // Osilasi halus
            float realisticPing = basePing + pingVariation;
            realisticPing = Mathf.Clamp(realisticPing, 20f, 60f); // Range wajar

            string pingColor = realisticPing < 35 ? "00FF00" :
                              realisticPing < 50 ? "FFFF00" : "FF0000";

            pingText.text = $"<color=#{pingColor}>PING: {realisticPing:0}ms</color>";
        }
    }

    // ✅ METHOD UNTUK REAL PING (jika ada network)
    public void UpdateRealPing(float realPing)
    {
        if (pingText != null)
        {
            string pingColor = realPing < 50 ? "00FF00" :
                              realPing < 100 ? "FFFF00" : "FF0000";

            pingText.text = $"<color=#{pingColor}>PING: {realPing:0}ms</color>";
        }
    }

    void ToggleVisibility()
    {
        if (fpsText != null) fpsText.gameObject.SetActive(!fpsText.gameObject.activeInHierarchy);
        if (pingText != null) pingText.gameObject.SetActive(!pingText.gameObject.activeInHierarchy);
    }
}