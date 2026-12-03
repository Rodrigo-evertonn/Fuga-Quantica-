using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private Transform destino;

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (destino != null && colisao.TryGetComponent(out Jogador jogador))
        {
            jogador.TeleportarPara(destino.position);
        }
    }
}
