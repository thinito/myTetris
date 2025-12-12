using UnityEngine;
using UnityEngine.UI;

public class NextPieceManager : MonoBehaviour
{
    // Referência para o componente Image na UI
    public Image imagemProximaPeca;

    // Array para armazenar os sprites de todas as peças possíveis
    public Sprite[] spritesDasPecas;

    void Start()
    {
        // Garante que a referência foi configurada
        if (imagemProximaPeca == null)
        {
            Debug.LogError("A referência para 'imagemProximaPeca' não foi definida no Inspector.");
        }
    }

    // Método para atualizar a exibição da próxima peça
    public void AtualizarProximaPeca(int indiceDaPeca)
    {
        // Verifica se o índice é válido
        if (indiceDaPeca >= 0 && indiceDaPeca < spritesDasPecas.Length)
        {
            // Altera o sprite exibido para o da nova peça
            imagemProximaPeca.sprite = spritesDasPecas[indiceDaPeca];
        }
        else
        {
            Debug.LogError("Índice de peça inválido: " + indiceDaPeca);
        }
    }
}