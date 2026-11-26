using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class TelaSelecao : MonoBehaviour
{
    public RoboData[] robos;             // arraste os 5 RoboData
    public InputActionAsset controles;
    public TMP_Text textoP1, textoP2;

    int[] indice = new int[2];
    bool[] pronto = new bool[2];
    float[] proximaTroca = new float[2];
    InputActionMap[] mapas;
    bool iniciando;

    void Start()
    {
        controles.Enable();
        mapas = new[] { controles.FindActionMap("Jogador1"), controles.FindActionMap("Jogador2") };

        mapas[0].FindAction("Acao").performed += _ => Confirmar(0);
        mapas[1].FindAction("Acao").performed += _ => Confirmar(1);

        Atualizar();
    }

    void Update()
    {
        if (!pronto[0]) Trocar(0, mapas[0].FindAction("Andar").ReadValue<Vector2>().x);
        if (!pronto[1]) Trocar(1, mapas[1].FindAction("Andar").ReadValue<Vector2>().x);

        if (pronto[0] && pronto[1] && !iniciando)
        {
            iniciando = true;
            IniciarPartida();
        }
    }

    void Trocar(int i, float x)
    {
        if (Mathf.Abs(x) < 0.5f || Time.time < proximaTroca[i]) return;
        proximaTroca[i] = Time.time + 0.25f;
        indice[i] = (indice[i] + (x > 0 ? 1 : -1) + robos.Length) % robos.Length;
        Atualizar();
    }

    void Confirmar(int i)
    {
        pronto[i] = true;
        Atualizar();
    }

    void Atualizar()
    {
        textoP1.text = $"Jogador 1: {robos[indice[0]].nomeRobo} {(pronto[0] ? "(PRONTO)" : "")}";
        textoP2.text = $"Jogador 2: {robos[indice[1]].nomeRobo} {(pronto[1] ? "(PRONTO)" : "")}";
    }

    void IniciarPartida()
    {
        var sessao = SessaoJogo.Instancia;
        sessao.robo1 = robos[indice[0]];
        sessao.robo2 = robos[indice[1]];
        sessao.cor1 = sessao.robo1.corPrimaria;

        // se for o mesmo robô, o Jogador 2 recebe a cor secundária
        sessao.cor2 = indice[0] == indice[1] ? sessao.robo2.corSecundaria : sessao.robo2.corPrimaria;

        SceneManager.LoadScene("Gameplay");
    }
}