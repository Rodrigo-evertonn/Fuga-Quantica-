using UnityEngine;
using UnityEngine.InputSystem;

public sealed class JogadorQuantico : MonoBehaviour
{
    private Rigidbody2D corpo;
    private Vector2 direcao;
    private Vector2 ultimaDirecao = Vector2.right;
    private float proximoTeleporte;

    public bool TeleporteDisponivel => Time.time >= proximoTeleporte;

    private void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            return;
        }

        direcao = new Vector2(
            (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed ? 1f : 0f) - (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed ? 1f : 0f),
            (teclado.wKey.isPressed || teclado.upArrowKey.isPressed ? 1f : 0f) - (teclado.sKey.isPressed || teclado.downArrowKey.isPressed ? 1f : 0f));

        if (direcao.sqrMagnitude > 0.01f)
        {
            direcao.Normalize();
            ultimaDirecao = direcao;
        }

        if (teclado.spaceKey.wasPressedThisFrame && TeleporteDisponivel)
        {
            Vector2 destino = corpo.position + ultimaDirecao * 2.65f;
            destino.x = Mathf.Clamp(destino.x, -11.35f, 11.35f);
            destino.y = Mathf.Clamp(destino.y, -5.75f, 5.75f);
            corpo.position = destino;
            proximoTeleporte = Time.time + 1.25f;
        }
    }

    private void FixedUpdate()
    {
        corpo.MovePosition(corpo.position + direcao * (4.1f * Time.fixedDeltaTime));
    }

    public void Renascer(Vector2 posicao)
    {
        corpo.linearVelocity = Vector2.zero;
        corpo.position = posicao;
    }
}
