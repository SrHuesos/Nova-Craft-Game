using UnityEngine;
using UnityEngine.UI;

public class VictoryRestartButton : MonoBehaviour
{
    private void Awake()
    {
        Button button = GetComponent<Button>();

        if (button == null)
        {
            Debug.LogError("VictoryRestartButton necesita un componente Button.", this);
            return;
        }

        button.onClick.RemoveListener(Restart);
        button.onClick.AddListener(Restart);

        Debug.Log("Botón de victoria conectado correctamente.", this);
    }

    public void Restart()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.RestartFromFirstScene("JardínOrquideas");
        }
        else
        {
            Debug.LogError("No se encontró una instancia de LevelManager.");
        }
    }
}
