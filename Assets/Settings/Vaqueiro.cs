using UnityEngine;
using UnityEngine.SceneManagement; // Necessário para reiniciar a fase
using TMPro; // Necessário para mexer no texto

public class VaqueiroCorrendo : MonoBehaviour
{
    [Header("Configurações de Velocidade")]
    public float velocidadeCorrer = 5f;
    public float velocidadeSubirDescer = 5f;

    [Header("Conexões (Arraste aqui)")]
    public GameObject boiAlvo;          // Arraste o Boi aqui
    public GameObject telaFimDeJogo;    // Arraste o Painel "TelaFimDeJogo" aqui
    public TextMeshProUGUI textoResultado; // Arraste o texto que diz "Valeu Boi" aqui

    // Variáveis internas (não precisa mexer)
    private bool boiNaFaixa = false;    // O boi está na mira?
    private bool jogoAcabou = false;    // O jogo está parado?

    void Update()
    {
        // --- CENÁRIO 1: O JOGO ACABOU ---
        if (jogoAcabou == true)
        {
            // Se o jogo acabou, o Espaço serve para REINICIAR
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Time.timeScale = 1; // Descongela o tempo
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Recarrega a fase
            }
            return; // Para o código aqui (não deixa o boneco se mexer)
        }

        // --- CENÁRIO 2: O JOGO ESTÁ RODANDO ---
        
        // 1. Movimento Automático (Direita)
        transform.Translate(Vector3.right * velocidadeCorrer * Time.deltaTime);

        // 2. Movimento Manual (Cima/Baixo)
        float moveY = Input.GetAxis("Vertical");
        transform.Translate(Vector3.up * moveY * velocidadeSubirDescer * Time.deltaTime);

        // 3. Ação (Espaço para Derrubar)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            VerificarDerrubada();
        }
    }

    void VerificarDerrubada()
    {
        // Congela o jogo e mostra a tela
        jogoAcabou = true;
        Time.timeScale = 0; // Pausa tudo
        telaFimDeJogo.SetActive(true); // Mostra o painel

        if (boiNaFaixa)
        {
            // VITÓRIA
            textoResultado.text = "VALEU BOI!";
            textoResultado.color = Color.green;
            if (boiAlvo != null) Destroy(boiAlvo); // O boi some
        }
        else
        {
            // DERROTA
            textoResultado.text = "ZERO BOI!";
            textoResultado.color = Color.red;
        }
    }

    // Detecção da Faixa (Colisão)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Faixa")) boiNaFaixa = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Faixa")) boiNaFaixa = false;
    }
}