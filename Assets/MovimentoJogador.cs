using UnityEngine;

public class MovimentoJogador : MonoBehaviour
{
    // Velocidade do movimento constante para a frente
    public float forwardSpeed = 5f;

    // Velocidade do movimento controlado pelo jogador
    public float moveSpeed = 5f;

    private Rigidbody rb;

    void Start()
    {
        // Referência ao Rigidbody do cubo
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // --- 3.1 Movimento constante para a frente ---
        rb.AddForce(transform.forward * forwardSpeed, ForceMode.Acceleration);

        // --- 3.2 Controlo com teclas ---
        // Obter input das setas ou WASD
        float moveHorizontal = Input.GetAxis("Horizontal"); // setas esquerda/direita ou A/D
        float moveVertical = Input.GetAxis("Vertical");     // setas frente/trás ou W/S

        // Criar vetor de movimento baseado nas teclas
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Aplicar força para mover o cubo
        rb.AddForce(movement * moveSpeed);
    }
}

