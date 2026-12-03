using UnityEngine;
using UnityEngine.InputSystem;

public class Jogador : MonoBehaviour
{
    [SerializeField] private float velocidade = 4.1f;
    [SerializeField] private float distanciaTeleporte = 2.65f;
    [SerializeField] private float recargaTeleporte = 1.25f;
    [SerializeField] private Vector2 limiteMinimo = new Vector2(-11.35f, -5.75f);
    [SerializeField] private Vector2 limiteMaximo = new Vector2(11.35f, 5.75f);

    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer visual;

    private Rigidbody2D rig;
    private Vector2 posicaoInicial;
    private Vector2 direcao;
    private Vector2 ultimaDirecao = Vector2.right;
    private float proximoTeleporte;

    public bool TeleporteDisponivel => Time.time >= proximoTeleporte;

    void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
        posicaoInicial = rig.position;
    }

    void FixedUpdate()
    {
        rig.linearVelocity = direcao * velocidade;
    }

    public void OnMove(InputAction.CallbackContext input)
    {
        direcao = input.ReadValue<Vector2>();
        animator.SetBool("Andando", direcao != Vector2.zero);
        if (direcao.x != 0f)
        {
            visual.flipX = direcao.x < 0f;
        }

        if (direcao != Vector2.zero)
        {
            ultimaDirecao = direcao.normalized;
        }
    }

    public void OnTeleportar(InputAction.CallbackContext input)
    {
        if (!input.performed || !TeleporteDisponivel)
        {
            return;
        }

        Vector2 destino = rig.position + ultimaDirecao * distanciaTeleporte;
        destino.x = Mathf.Clamp(destino.x, limiteMinimo.x, limiteMaximo.x);
        destino.y = Mathf.Clamp(destino.y, limiteMinimo.y, limiteMaximo.y);
        TeleportarPara(destino);
        proximoTeleporte = Time.time + recargaTeleporte;
    }

    public void TeleportarPara(Vector2 destino)
    {
        rig.position = destino;
        animator.SetTrigger("Teleportar");
    }

    void OnTriggerEnter2D(Collider2D colisao)
    {
        GameManager gerenciador = GameManager.instancia;
        if (gerenciador == null)
        {
            return;
        }

        if (colisao.CompareTag("Bateria"))
        {
            gerenciador.ColetarBateria(colisao.gameObject);
        }
        else if (colisao.CompareTag("Perigo"))
        {
            gerenciador.Falhar();
        }
        else if (colisao.CompareTag("Finish"))
        {
            gerenciador.ConcluirFase();
        }
    }

    public void Renascer()
    {
        rig.linearVelocity = Vector2.zero;
        rig.position = posicaoInicial;
        ultimaDirecao = Vector2.right;
        proximoTeleporte = 0f;
    }
}
