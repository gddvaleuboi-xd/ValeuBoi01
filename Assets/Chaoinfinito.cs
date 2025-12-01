using UnityEngine;

public class ChaoInfinito : MonoBehaviour
{
    private Transform cameraTransform;
    private float larguraDoSprite;

    void Start()
    {
        // 1. Acha a câmera automaticamente
        cameraTransform = Camera.main.transform;

        // 2. Mede o tamanho da imagem (largura) automaticamente
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        larguraDoSprite = sprite.bounds.size.x;
    }

    void Update()
    {
        // 3. Verifica se a câmera já passou completamente por este pedaço de chão
        // (Posição da Câmera > Posição do Chão + Largura)
        if (cameraTransform.position.x > transform.position.x + larguraDoSprite)
        {
            // 4. O Pulo do Sapo: Move este chão para a frente
            // Multiplica por 2 porque temos 2 chãos na cena
            Vector3 novaPosicao = transform.position;
            novaPosicao.x += larguraDoSprite * 2; 
            transform.position = novaPosicao;
        }
    }
}