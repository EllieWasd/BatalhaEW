using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TelaVitoria : MonoBehaviour
{
    public TMP_Text textoTitulo;
    public TMP_Text textoRobo;

    void Start()
    {
        var sessao = SessaoJogo.Instancia;
        textoTitulo.text = $"Jogador {sessao.vencedor} venceu!";
        RoboData robo = sessao.vencedor == 1 ? sessao.robo1 : sessao.robo2;
        textoRobo.text = $"Robô: {robo.nomeRobo}";
    }

    public void VoltarSelecao() => SceneManager.LoadScene("Selecao");
}