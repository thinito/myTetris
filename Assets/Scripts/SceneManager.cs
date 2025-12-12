using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneController : MonoBehaviour
{
    [Header("Configurações de Transição")]
    public float transitionTime = 1.5f;
    public Animator transitionAnimator;

    // Singleton pattern para acesso global
    public static SceneController Instance { get; private set; }

    private void Awake()
    {
        // Implementação do singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persiste entre cenas
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Métodos públicos para trocar cenas
    public void LoadMainMenu() => StartCoroutine(LoadSceneCoroutine(0));
    public void LoadGame() => StartCoroutine(LoadSceneCoroutine(1));
    public void LoadPause() => StartCoroutine(LoadSceneCoroutine(2));
    public void ReloadCurrentScene() => StartCoroutine(LoadSceneCoroutine(SceneManager.GetActiveScene().buildIndex));

    // Corrotina para transição suave
    private IEnumerator LoadSceneCoroutine(int sceneIndex)
    {
        // Dispara animação de saída
        if (transitionAnimator != null)
            transitionAnimator.SetTrigger("Start");

        // Aguarda a transição
        yield return new WaitForSeconds(transitionTime);

        // Carrega a nova cena
        SceneManager.LoadScene(sceneIndex);

        // Dispara animação de entrada (se estiver na nova cena)
        // Nota: Isso requer que o SceneController persista entre cenas
    }
}