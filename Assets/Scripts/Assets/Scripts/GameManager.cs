using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Status do Jogo")]
    public int lives = 3;
    public int score = 0;
    public int collectedCells = 0;
    public int totalCellsInLevel = 5;

    [Header("Elementos de HUD (Canvas)")]
    public Text livesText;
    public Text scoreText;
    public Text cellsText;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        UpdateHUD();
    }

    public void AddEnergyCell(int points)
    {
        collectedCells++;
        score += points;
        UpdateHUD();
    }

    public void TakeDamage(int damage)
    {
        lives -= damage;
        UpdateHUD();
        if (lives <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void NextLevel()
    {
        if (collectedCells >= totalCellsInLevel)
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(nextIndex);
            else
                SceneManager.LoadScene(0);
        }
    }

    void UpdateHUD()
    {
        if (livesText) livesText.text = "Vidas: " + lives;
        if (scoreText) scoreText.text = "Pontos: " + score;
        if (cellsText) cellsText.text = $"Células: {collectedCells}/{totalCellsInLevel}";
    }
}
