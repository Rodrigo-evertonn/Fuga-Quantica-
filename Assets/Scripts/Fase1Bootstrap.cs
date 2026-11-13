using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Monta a primeira fase em tempo de execução. A opção mantém a cena simples
/// para que os próximos integrantes possam substituir as formas por sprites
/// sem alterar as regras da fase.
/// </summary>
[ExecuteAlways]
public sealed class Fase1Bootstrap : MonoBehaviour
{
    public static Fase1Bootstrap Instance { get; private set; }

    private readonly List<Bateria> baterias = new();
    private readonly HashSet<Bateria> bateriasContabilizadas = new();
    private readonly List<GameObject> decoracoes = new();
    private JogadorQuantico jogador;
    private CapsulaFuga capsula;
    private Sprite quadrado;
    private int coletadas;
    private bool concluida;

    private readonly Color fundo = new(0.025f, 0.035f, 0.085f);
    private readonly Color piso = new(0.09f, 0.14f, 0.23f);
    private readonly Color parede = new(0.18f, 0.24f, 0.35f);
    private readonly Color ciano = new(0.12f, 0.9f, 1f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CriarFase()
    {
        if (FindFirstObjectByType<Fase1Bootstrap>() == null)
        {
            new GameObject("Fase 1 - Fuga Quantica").AddComponent<Fase1Bootstrap>();
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        quadrado = CriarSpriteQuadrado();
        LimparElementosAnteriores();
        ConfigurarCamera();
        ConstruirMapa();
        CriarJogador();
    }

    private void LimparElementosAnteriores()
    {
        // Migra a versão anterior, que agrupava tudo em um único objeto.
        GameObject grupoAntigo = GameObject.Find("Elementos da Fase 1");
        if (grupoAntigo != null)
        {
            DestruirObjeto(grupoAntigo);
        }

        foreach (Fase1Gerado elemento in FindObjectsByType<Fase1Gerado>(FindObjectsSortMode.None))
        {
            DestruirObjeto(elemento.gameObject);
        }
    }

    private static void DestruirObjeto(GameObject objeto)
    {
        if (Application.isPlaying)
        {
            Destroy(objeto);
            return;
        }
        DestroyImmediate(objeto);
    }

    private void ConfigurarCamera()
    {
        Camera cameraPrincipal = Camera.main;
        if (cameraPrincipal == null)
        {
            cameraPrincipal = new GameObject("Main Camera").AddComponent<Camera>();
            cameraPrincipal.tag = "MainCamera";
        }

        cameraPrincipal.orthographic = true;
        cameraPrincipal.orthographicSize = 7.7f;
        cameraPrincipal.transform.position = new Vector3(0f, 0f, -10f);
        cameraPrincipal.backgroundColor = fundo;
        cameraPrincipal.clearFlags = CameraClearFlags.SolidColor;
    }

    private void ConstruirMapa()
    {
        CriarBloco("Piso da estacao", Vector2.zero, new Vector2(25f, 14f), piso, -3, false);

        // Moldura da estação. Os corredores são propositalmente compactos,
        // no mesmo escopo de uma única fase introdutória do projeto de referência.
        CriarParede("Parede norte", new Vector2(0f, 6.6f), new Vector2(25f, 0.6f));
        CriarParede("Parede sul", new Vector2(0f, -6.6f), new Vector2(25f, 0.6f));
        CriarParede("Parede oeste", new Vector2(-12.2f, 0f), new Vector2(0.6f, 14f));
        CriarParede("Parede leste", new Vector2(12.2f, 0f), new Vector2(0.6f, 14f));
        CriarParede("Modulo central", new Vector2(-1.5f, 1.2f), new Vector2(5.6f, 0.6f));
        CriarParede("Modulo inferior", new Vector2(2.9f, -2.35f), new Vector2(0.6f, 4.8f));
        CriarParede("Modulo superior", new Vector2(6.2f, 3.8f), new Vector2(3.4f, 0.6f));
        CriarParede("Modulo lateral", new Vector2(-7.2f, -1.3f), new Vector2(0.6f, 4.3f));

        // Faixas luminosas distinguem o estilo de estação espacial sem exigir assets externos.
        CriarDecoracao("Luz norte", new Vector2(0f, 6.18f), new Vector2(21.5f, 0.07f), ciano, -1);
        CriarDecoracao("Luz sul", new Vector2(0f, -6.18f), new Vector2(21.5f, 0.07f), ciano, -1);
        CriarDecoracao("Luz oeste", new Vector2(-11.78f, 0f), new Vector2(0.07f, 11.5f), ciano, -1);
        CriarDecoracao("Luz leste", new Vector2(11.78f, 0f), new Vector2(0.07f, 11.5f), ciano, -1);
        CriarDecoracao("Painel central", new Vector2(-1.5f, 1.62f), new Vector2(4.7f, 0.08f), ciano, -1);
        CriarDecoracao("Painel inferior", new Vector2(3.3f, -0.3f), new Vector2(0.08f, 3.6f), ciano, -1);

        CriarAbismo("Abismo 1", new Vector2(-3.8f, -3.8f), new Vector2(3.6f, 1.5f));
        CriarAbismo("Abismo 2", new Vector2(7.3f, 0.1f), new Vector2(2.3f, 1.25f));
        CriarLaser("Laser de seguranca A", new Vector2(-8.9f, 1.55f), new Vector2(4f, 0.16f));
        CriarLaser("Laser de seguranca B", new Vector2(5.75f, -4.65f), new Vector2(0.16f, 2.7f));

        CriarBateria(new Vector2(-9.3f, 3.6f));
        CriarBateria(new Vector2(-0.2f, -4.35f));
        CriarBateria(new Vector2(8.8f, 2.35f));
        capsula = CriarCapsula(new Vector2(9.1f, -4.15f));
    }

    private void CriarJogador()
    {
        GameObject objeto = CriarBloco("Astronauta", new Vector2(-9.4f, -4.45f), new Vector2(0.72f, 0.72f), Color.white, 2, false);
        objeto.AddComponent<CircleCollider2D>().radius = 0.48f;
        Rigidbody2D corpo = objeto.AddComponent<Rigidbody2D>();
        corpo.gravityScale = 0f;
        corpo.freezeRotation = true;
        jogador = objeto.AddComponent<JogadorQuantico>();
    }

    private void CriarParede(string nome, Vector2 posicao, Vector2 tamanho)
    {
        GameObject bloco = CriarBloco(nome, posicao, tamanho, parede, 0, true);
        CriarDecoracao(nome + " - trilho", posicao + Vector2.up * (tamanho.y * 0.23f), new Vector2(tamanho.x * 0.78f, 0.07f), new Color(0.42f, 0.55f, 0.68f), 1);
    }

    private void CriarAbismo(string nome, Vector2 posicao, Vector2 tamanho)
    {
        GameObject abismo = CriarBloco(nome, posicao, tamanho, new Color(0.008f, 0.012f, 0.035f), -1, false);
        BoxCollider2D colisor = abismo.AddComponent<BoxCollider2D>();
        colisor.isTrigger = true;
        abismo.AddComponent<Perigo>();
        CriarDecoracao(nome + " - borda", posicao + Vector2.up * (tamanho.y * 0.5f), new Vector2(tamanho.x, 0.08f), new Color(0.35f, 0.2f, 0.62f), 0);
    }

    private void CriarLaser(string nome, Vector2 posicao, Vector2 tamanho)
    {
        GameObject laser = CriarBloco(nome, posicao, tamanho, new Color(1f, 0.17f, 0.47f), 1, false);
        BoxCollider2D colisor = laser.AddComponent<BoxCollider2D>();
        colisor.isTrigger = true;
        laser.AddComponent<Perigo>();
    }

    private void CriarBateria(Vector2 posicao)
    {
        GameObject objeto = CriarBloco("Bateria", posicao, new Vector2(0.48f, 0.7f), new Color(1f, 0.78f, 0.16f), 1, false);
        BoxCollider2D colisor = objeto.AddComponent<BoxCollider2D>();
        colisor.isTrigger = true;
        Bateria bateria = objeto.AddComponent<Bateria>();
        baterias.Add(bateria);
    }

    private CapsulaFuga CriarCapsula(Vector2 posicao)
    {
        GameObject objeto = CriarBloco("Capsula de Fuga", posicao, new Vector2(1.25f, 1.6f), new Color(0.16f, 0.2f, 0.3f), 1, false);
        BoxCollider2D colisor = objeto.AddComponent<BoxCollider2D>();
        colisor.isTrigger = true;
        CapsulaFuga componente = objeto.AddComponent<CapsulaFuga>();
        componente.DefinirVisual(quadrado);
        return componente;
    }

    private GameObject CriarBloco(string nome, Vector2 posicao, Vector2 tamanho, Color cor, int ordem, bool colisor)
    {
        GameObject objeto = new(nome);
        // A prévia fica visível no Hierarchy, sem salvar scripts temporários na cena.
        if (!Application.isPlaying)
        {
            objeto.hideFlags = HideFlags.DontSaveInEditor;
        }
        objeto.transform.position = posicao;
        objeto.AddComponent<Fase1Gerado>();
        objeto.transform.localScale = new Vector3(tamanho.x, tamanho.y, 1f);
        SpriteRenderer renderizador = objeto.AddComponent<SpriteRenderer>();
        renderizador.sprite = quadrado;
        renderizador.color = cor;
        renderizador.sortingOrder = ordem;
        if (colisor)
        {
            objeto.AddComponent<BoxCollider2D>();
        }
        return objeto;
    }

    private void CriarDecoracao(string nome, Vector2 posicao, Vector2 tamanho, Color cor, int ordem)
    {
        decoracoes.Add(CriarBloco(nome, posicao, tamanho, cor, ordem, false));
    }

    private Sprite CriarSpriteQuadrado()
    {
        Texture2D textura = new(1, 1);
        if (!Application.isPlaying)
        {
            textura.hideFlags = HideFlags.DontSaveInEditor;
        }
        textura.SetPixel(0, 0, Color.white);
        textura.Apply();
        Sprite sprite = Sprite.Create(textura, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        if (!Application.isPlaying)
        {
            sprite.hideFlags = HideFlags.DontSaveInEditor;
        }
        return sprite;
    }

    public void Coletar(Bateria bateria)
    {
        if (concluida || bateria == null || !bateriasContabilizadas.Add(bateria))
        {
            return;
        }
        bateria.MarcarColetada();
        coletadas++;
        if (coletadas == baterias.Count)
        {
            capsula.Ativar();
        }
    }

    public void Falhar()
    {
        if (concluida)
        {
            return;
        }
        coletadas = 0;
        bateriasContabilizadas.Clear();
        foreach (Bateria bateria in baterias)
        {
            bateria.Restaurar();
        }
        capsula.Desativar();
        jogador.Renascer(new Vector2(-9.4f, -4.45f));
    }

    public void ConcluirFase()
    {
        concluida = true;
    }

    public int BateriasColetadas => coletadas;
    public int TotalBaterias => baterias.Count;
    public bool FaseConcluida => concluida;

    private void OnGUI()
    {
        GUIStyle titulo = new(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft, normal = { textColor = ciano } };
        GUIStyle texto = new(GUI.skin.label) { fontSize = 16, normal = { textColor = Color.white } };
        GUI.Box(new Rect(18, 18, 285, 112), "");
        GUI.Label(new Rect(34, 29, 260, 30), "FUGA QUÂNTICA", titulo);
        GUI.Label(new Rect(34, 63, 240, 24), $"BATERIAS  {coletadas} / {baterias.Count}", texto);
        GUI.Label(new Rect(34, 88, 250, 24), jogador != null && jogador.TeleporteDisponivel ? "TELEPORTE  PRONTO [Espaço]" : "TELEPORTE  RECARGANDO", texto);
        GUI.Label(new Rect(18, Screen.height - 39, 720, 25), "WASD / setas: mover  •  Espaço: teleporte  •  Colete as baterias para liberar a cápsula", texto);
        if (concluida)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 185, Screen.height * 0.5f - 60, 370, 120), "");
            GUIStyle centro = new(titulo) { alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(Screen.width * 0.5f - 175, Screen.height * 0.5f - 42, 350, 35), "FASE 1 CONCLUÍDA", centro);
            GUI.Label(new Rect(Screen.width * 0.5f - 160, Screen.height * 0.5f, 320, 28), "A cápsula alcançou o próximo setor.", texto);
        }
    }
}
