using UnityEngine;

// Marcador para reconstruir a prévia no editor sem deixar duplicatas na cena.
public sealed class Fase1Gerado : MonoBehaviour { }

public sealed class Bateria : MonoBehaviour
{
    public bool Coletada { get; private set; }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<JogadorQuantico>() != null)
        {
            Fase1Bootstrap.Instance.Coletar(this);
        }
    }

    public void MarcarColetada()
    {
        Coletada = true;
        gameObject.SetActive(false);
    }

    public void Restaurar()
    {
        Coletada = false;
        gameObject.SetActive(true);
    }
}

public sealed class Perigo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<JogadorQuantico>() != null)
        {
            Fase1Bootstrap.Instance.Falhar();
        }
    }
}

public sealed class CapsulaFuga : MonoBehaviour
{
    private SpriteRenderer corpo;
    private SpriteRenderer luz;
    private bool ativada;

    public void DefinirVisual(Sprite sprite)
    {
        corpo = GetComponent<SpriteRenderer>();
        GameObject painel = new("Luz da capsula");
        if (!Application.isPlaying)
        {
            painel.hideFlags = HideFlags.DontSaveInEditor;
        }
        painel.transform.SetParent(transform);
        painel.transform.localPosition = Vector3.up * 0.22f;
        painel.transform.localScale = new Vector3(0.55f, 0.3f, 1f);
        luz = painel.AddComponent<SpriteRenderer>();
        luz.sprite = sprite;
        luz.sortingOrder = 2;
        Desativar();
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (ativada && outro.GetComponent<JogadorQuantico>() != null)
        {
            Fase1Bootstrap.Instance.ConcluirFase();
        }
    }

    public void Ativar()
    {
        ativada = true;
        corpo.color = new Color(0.15f, 0.82f, 0.95f);
        luz.color = new Color(1f, 0.84f, 0.18f);
    }

    public void Desativar()
    {
        ativada = false;
        if (corpo != null)
        {
            corpo.color = new Color(0.16f, 0.2f, 0.3f);
        }
        if (luz != null)
        {
            luz.color = new Color(0.3f, 0.34f, 0.42f);
        }
    }
}
