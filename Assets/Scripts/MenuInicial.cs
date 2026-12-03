using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuInicial : MonoBehaviour
{
    [SerializeField] private GameObject painelPrincipal;
    [SerializeField] private GameObject painelOpcoes;
    [SerializeField] private Button botaoOpcoes;
    [SerializeField] private Button botaoTelaCheia;
    [SerializeField] private Text estadoTelaCheia;
    [SerializeField] private Text estadoDicas;

    private const string ChaveTelaCheia = "TelaCheia";
    private const string ChaveDicas = "MostrarDicas";

    public static bool MostrarDicas => PlayerPrefs.GetInt(ChaveDicas, 1) == 1;
    private bool telaCheia;

    void Start()
    {
        telaCheia = PlayerPrefs.GetInt(ChaveTelaCheia, Screen.fullScreen ? 1 : 0) == 1;
        if (telaCheia != Screen.fullScreen)
        {
            Screen.fullScreen = telaCheia;
        }
        AtualizarOpcoes();
    }

    void Update()
    {
        if (painelOpcoes.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Voltar();
        }
    }

    public void ComecarJogo()
    {
        SceneManager.LoadScene("Fase principal");
    }

    public void AbrirOpcoes()
    {
        painelPrincipal.SetActive(false);
        painelOpcoes.SetActive(true);
        EventSystem.current.SetSelectedGameObject(botaoTelaCheia.gameObject);
    }

    public void Voltar()
    {
        painelOpcoes.SetActive(false);
        painelPrincipal.SetActive(true);
        EventSystem.current.SetSelectedGameObject(botaoOpcoes.gameObject);
    }

    public void AlternarTelaCheia()
    {
        telaCheia = !telaCheia;
        Screen.fullScreen = telaCheia;
        PlayerPrefs.SetInt(ChaveTelaCheia, telaCheia ? 1 : 0);
        PlayerPrefs.Save();
        AtualizarOpcoes();
    }

    public void AlternarDicas()
    {
        PlayerPrefs.SetInt(ChaveDicas, MostrarDicas ? 0 : 1);
        PlayerPrefs.Save();
        AtualizarOpcoes();
    }

    private void AtualizarOpcoes()
    {
        estadoTelaCheia.text = telaCheia ? "Sim" : "Não";
        estadoDicas.text = MostrarDicas ? "Sim" : "Não";
    }
}
