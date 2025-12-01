using UnityEngine;

public class ControleVaqueiro : MonoBehaviour
{
    public float velocidadeCorrer = 5f; // Tem que ser a mesma do boi para eles andarem juntos
    public float velocidadeSubirDescer = 5f; // Velocidade das setinhas

    void Update()
    {
        // 1. Correr para a direita (Automático, igual o boi)
        transform.Translate(Vector3.right * velocidadeCorrer * Time.deltaTime);

        // 2. Subir e Descer (Você controla com W/S ou Setas)
        float mexerY = Input.GetAxis("Vertical");
        transform.Translate(Vector3.up * mexerY * velocidadeSubirDescer * Time.deltaTime);
    }
}