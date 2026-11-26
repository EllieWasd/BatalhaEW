using UnityEngine;

[CreateAssetMenu(fileName = "NovoRobo", menuName = "Robos/RoboData")]
public class RoboData : ScriptableObject
{
    [Header("Identidade")]
    public string nomeRobo = "Robo";
    public GameObject modelo;          // modelo do robo pra ca
    public Color corPrimaria = Color.red;
    public Color corSecundaria = Color.blue;

    [Header("Status")]
    public float escala = 1f;              // tamanho
    public float velocidadeInicial = 6f;   // velocidade máxima sem moedas
    public float aceleracao = 24f;
    public float massa = 1f;
    public float forcaEmpurrao = 12f;      // força máxima do empurrão
    public float alcanceEmpurrao = 2.5f;   // distância máxima para empurrar
    public float tempoRecarga = 2f;        // segundos até a barra encher
}