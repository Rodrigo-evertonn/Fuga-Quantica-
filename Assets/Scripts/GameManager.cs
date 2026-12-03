using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia { get; private set; }

    [SerializeField] private Jogador jogador;
    [SerializeField] private GameObject[] baterias;
    [SerializeField] private CapsulaFuga capsula;
    [SerializeField] private Text textoBaterias;
    [SerializeField] private Text textoTeleporte;
    [SerializeField] private GameObject dicasDeControle;

    private int bateriasColetadas;
    private bool concluida;
    private bool reiniciarFase;

    void Awake()
    {
        instancia = this;
    }

    void OnDestroy()
    {
        if (instancia == this)
        {
            instancia = null;
        }
    }

    void Start()
    {
        if (dicasDeControle != null)
        {
            dicasDeControle.SetActive(MenuInicial.MostrarDicas);
        }
        AtualizarBaterias();
    }

    void LateUpdate()
    {
        if (reiniciarFase)
        {
            reiniciarFase = false;
            bateriasColetadas = 0;
            jogador.Renascer();

            foreach (GameObject bateria in baterias)
            {
                bateria.SetActive(true);
            }

            AtualizarBaterias();
        }

        textoTeleporte.text = jogador.TeleporteDisponivel
            ? "TELEPORTE CURTO [Espaço]"
            : "TELEPORTE EM RECARGA";
    }

    public void ColetarBateria(GameObject bateria)
    {
        if (concluida || reiniciarFase || !bateria.activeSelf || Array.IndexOf(baterias, bateria) < 0)
        {
            return;
        }

        bateria.SetActive(false);
        bateriasColetadas++;
        AtualizarBaterias();
    }

    public void Falhar()
    {
        if (!concluida)
        {
            reiniciarFase = true;
        }
    }

    public void ConcluirFase()
    {
        if (concluida || reiniciarFase || bateriasColetadas != baterias.Length)
        {
            return;
        }

        concluida = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void AtualizarBaterias()
    {
        textoBaterias.text = $"BATERIAS  {bateriasColetadas} / {baterias.Length}";
        capsula.DefinirAtiva(bateriasColetadas == baterias.Length);
    }
}
