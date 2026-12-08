
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int enemiesToWin = 10;
    public int enemiesKilled = 0;

    public int puntos = 0;

    public TMP_Text enemiesText;
    public TMP_Text puntosText;
    public TMP_Text victoryText;
    public TMP_Text defeatText;

    public GameObject restartButton;
    public GameObject menuButton;
    public GameObject defeatImage;

    public AudioSource musicaFondo;
    public AudioSource musicaVictoria;
    public AudioSource musicaDerrota;

    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;

        victoryText.gameObject.SetActive(false);
        defeatText.gameObject.SetActive(false);
        restartButton.SetActive(false);
        menuButton.SetActive(false);
        defeatImage.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        musicaFondo.Play();

        UpdateUI();
    }

    public void AddEnemyKilled()
    {
        if (gameEnded) return;

        enemiesKilled++;

        UpdateUI();

        if (enemiesKilled >= enemiesToWin)
        {
            gameEnded = true;

            victoryText.gameObject.SetActive(true);
            victoryText.text = "¡El amor siempre gana!";

            restartButton.SetActive(true);
            menuButton.SetActive(true);

            musicaFondo.Stop();
            musicaVictoria.Play();

            UnlockMouse();

            Time.timeScale = 0f;
        }
    }

    public void SumarPuntos(int cantidad)
    {
        if (gameEnded) return;

        puntos += cantidad;

        UpdateUI();
    }

    public void PlayerDefeated()
    {
        if (gameEnded) return;

        gameEnded = true;

        defeatText.gameObject.SetActive(true);
        defeatText.text = "¡Perdiste baby!";

        defeatImage.SetActive(true);
        restartButton.SetActive(true);
        menuButton.SetActive(true);

        musicaFondo.Stop();
        musicaDerrota.Play();

        UnlockMouse();

        Time.timeScale = 0f;
    }

    void UpdateUI()
    {
        enemiesText.text = "Elvis eliminados: " + enemiesKilled + "/" + enemiesToWin;
        puntosText.text = "Puntos: " + puntos;
    }

    void UnlockMouse()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MenuPrincipal");
    }
}
