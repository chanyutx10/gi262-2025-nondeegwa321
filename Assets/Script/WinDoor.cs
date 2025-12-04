using UnityEngine;
using UnityEngine.SceneManagement;

public class WinDoor : MonoBehaviour
{
    public GameObject winScreenUI;    // ลาก Canvas ของ WinScreen
    public AudioSource winAudio;      // เสียง Win

    private bool hasWon = false;

    void Start()
    {
        if (winScreenUI != null)
            winScreenUI.SetActive(false);  // ปิดไว้ก่อน
    }

    private void OnTriggerEnter(Collider other)
    {
        // ตรวจว่า Player1 หรือ Player2 ชน
        if (!hasWon && other.CompareTag("Player"))
        {
            hasWon = true;
            ShowWinScreen();
        }
    }

    void ShowWinScreen()
    {
        if (winAudio != null)
            winAudio.Play();

        if (winScreenUI != null)
            winScreenUI.SetActive(true);

        Time.timeScale = 0f;  // หยุดเกม
    }

    // ปุ่ม UI → กลับ Main Menu
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // ปุ่ม UI → รีสตาร์ทเกม
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}