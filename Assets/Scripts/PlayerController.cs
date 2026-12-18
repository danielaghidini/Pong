using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    public float speed = 5f;

    // Teclas de cada jogador (troque no Inspector)
    public KeyCode keyUp = KeyCode.W;
    public KeyCode keyDown = KeyCode.S;

    public bool isPlayer = true;
    public SpriteRenderer spriteRenderer;

    void Start()
    {
        if (isPlayer)
            spriteRenderer.color = SaveController.Instance.colorPlayer;
        else
            spriteRenderer.color = SaveController.Instance.colorEnemy;
    }

    void Update()
    {
        // Lê as teclas: para cima = 1, para baixo = -1, nenhuma = 0
        float moveInput = 0f;
        if (Input.GetKey(keyUp)) moveInput = 1f;
        if (Input.GetKey(keyDown)) moveInput = -1f;

        // Calcula a nova posição da raquete baseada na entrada e na velocidade
        Vector3 newPosition = transform.position + Vector3.up * moveInput * speed * Time.deltaTime;

        // Limita a posição vertical da raquete para que ela não saia da tela
        newPosition.y = Mathf.Clamp(newPosition.y, -4.5f, 4.5f);

        // Atualiza a posição da raquete
        transform.position = newPosition;
    }
}