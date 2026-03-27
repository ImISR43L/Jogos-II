using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [Header("Interface de Vitória")]
    [Tooltip("Arraste o painel de vitória da UI para cá. Necessário apenas na última fase.")]
    public GameObject victoryPanel;

    void Start()
    {
        // Garante que o painel de vitória comece oculto, caso você tenha esquecido ativado no Editor
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            
            // Verifica se existe uma próxima cena no Build Settings
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                // Como não há próxima cena, encerra o jogo e mostra a vitória
                ShowVictoryScreen();
            }
        }
    }

    private void ShowVictoryScreen()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true); // Exibe o texto/painel na tela
            Time.timeScale = 0f; // Pausa o jogo (para a movimentação da esfera e dos cubos)
            
            // Destrava e mostra o cursor do mouse para o jogador (útil se você for adicionar botões)
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Debug.LogWarning("Última fase concluída, mas o Victory Panel não foi atribuído no Inspetor!");
        }
    }
}