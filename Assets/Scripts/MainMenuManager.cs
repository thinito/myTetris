using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuButtonHandler : MonoBehaviour
{
    [Header("Referências de Botões")]
    public Button playButton;
    public Button optionsButton;
    public Button quitButton;

    void Start()
    {
        // Configura os listeners dos botões
        playButton.onClick.AddListener(OnPlayClicked);
        optionsButton.onClick.AddListener(OnOptionsClicked);
        quitButton.onClick.AddListener(OnQuitClicked);
    }

    private void OnPlayClicked()
    {
        Debug.Log("Botão Play pressionado!");

        // Opção 1: Transição direta
        SceneManager.LoadScene(1);


        //// Opção 2: Transição com efeito
        //if (SceneController.Instance != null)
        //{
        //    SceneController.Instance.LoadGame();
        //}
        //else
        //{
        //    // Fallback se não houver SceneController
        //    SceneManager.LoadScene(1);
        //}
    }

    private void OnOptionsClicked()
    {
        Debug.Log("Não implementado ainda");
        
    }

    private void OnQuitClicked()
    {
        Debug.Log("Saindo do jogo...");
        Application.Quit();

        // Para testar no Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}