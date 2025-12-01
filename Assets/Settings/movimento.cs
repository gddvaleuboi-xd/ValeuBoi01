using UnityEngine;

public class Movimento : MonoBehaviour
{
    public float velocidade = 5f;

    void Update()
    {
        // Isso faz o objeto andar para a direita sozinho
        transform.Translate(Vector3.right * velocidade * Time.deltaTime);
    }
}