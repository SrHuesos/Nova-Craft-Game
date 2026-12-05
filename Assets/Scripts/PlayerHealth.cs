using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Configuración de Salud")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Referencias de UI")]
    public GameObject gameOverPanel;
    public GameObject[] heartIcons;

    void Start()
    {
        currentHealth = maxHealth;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);

            Button[] buttons = gameOverPanel.GetComponentsInChildren<Button>(true);

            foreach (Button button in buttons)
            {
                if (button.gameObject.name == "BtnReiniciar" ||
                    button.gameObject.name == "PlayAgain")
                {
                    button.onClick.AddListener(RestartGame);
                    Debug.Log("Play Again conectado correctamente.", button);
                }
            }
        }

        UpdateHeartsUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHeartsUI();

        if (currentHealth <= 0)
        {
            TriggerGameOver();
        }
    }

    void UpdateHeartsUI()
    {
        for (int i = 0; i < heartIcons.Length; i++)
        {
            if (i < currentHealth)
                heartIcons[i].SetActive(true);
            else
                heartIcons[i].SetActive(false);
        }
    }

    void TriggerGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
