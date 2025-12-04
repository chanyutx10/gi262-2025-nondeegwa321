using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameOver : MonoBehaviour
{
    public void Back()
    {
        // โหลดซีนหมายเลข 1 แบบ Async
        SceneManager.LoadSceneAsync(1);
    }

    [Header("Player & UI")]
    public GameObject player1;          // Player
    public GameObject player2;
    public GameObject GameOverUI;      // Panel GameOver
    public Button backButton;          // ปุ่ม Back

    [Header("Audio")]
    public AudioSource caughtAudio;    // เสียงตอนโดนศัตรู

    [Header("Timing")]
    public float fadeDuration = 1f;
    public float displayDuration = 1f;

    private bool m_IsPlayerCaught = false;
    private bool m_HasAudioPlayed = false;
    private float m_Timer = 0f;

    void Start()
    {
        // เริ่มต้นปิด UI
        if (GameOverUI != null)
            GameOverUI.SetActive(false);

        // ตั้งปุ่ม Back
        if (backButton != null)
            backButton.onClick.AddListener(BackToGame);
    }

    // เรียกจาก Observer เวลาโดนศัตรู
    public void CaughtPlayer()
    {
        if (!m_IsPlayerCaught)
        {
            m_IsPlayerCaught = true;

            // แสดง GameOver
            if (GameOverUI != null)
                GameOverUI.SetActive(true);

            // เล่นเสียงตอนโดนศัตรู
            if (caughtAudio != null && !m_HasAudioPlayed)
            {
                caughtAudio.Play();
                m_HasAudioPlayed = true;
            }

            // หยุดเกมชั่วคราว
            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        if (m_IsPlayerCaught)
        {
            m_Timer += Time.unscaledDeltaTime;
        }
    }

    // ปุ่ม Back → ปิด UI + เล่นต่อ
    public void BackToGame()
    {
        if (GameOverUI != null)
            GameOverUI.SetActive(false);

        m_IsPlayerCaught = false;
        m_HasAudioPlayed = false;
        m_Timer = 0f;

        Time.timeScale = 1f;
    }
}