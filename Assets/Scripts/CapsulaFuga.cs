using UnityEngine;

public class CapsulaFuga : MonoBehaviour
{
    [SerializeField] private SpriteRenderer corpo;
    [SerializeField] private SpriteRenderer luz;
    [SerializeField] private Color corInativa = new Color(0.16f, 0.2f, 0.3f);
    [SerializeField] private Color luzInativa = new Color(0.3f, 0.34f, 0.42f);
    [SerializeField] private Color corAtiva = new Color(0.15f, 0.82f, 0.95f);
    [SerializeField] private Color luzAtiva = new Color(1f, 0.84f, 0.18f);

    public void DefinirAtiva(bool ativa)
    {
        corpo.color = ativa ? corAtiva : corInativa;
        luz.color = ativa ? luzAtiva : luzInativa;
    }
}
