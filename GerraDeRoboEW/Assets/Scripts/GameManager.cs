using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    public InputActionAsset controles;
    public RobotController prefabRobo;
    public Transform spawnP1, spawnP2;
    public Camera cameraPrincipal;      // NOVO: arraste a Main Camera aqui

    public event Action<int, int> PlacarMudou;

    public RobotController Robo1 { get; private set; }
    public RobotController Robo2 { get; private set; }
    public int VitoriasP1 { get; private set; }
    public int VitoriasP2 { get; private set; }

    bool rodando;

    void Awake() => Instancia = this;

    void Start()
    {
        var sessao = SessaoJogo.Instancia;
        controles.Enable();

        Robo1 = Instantiate(prefabRobo, spawnP1.position, Quaternion.identity);
        Robo2 = Instantiate(prefabRobo, spawnP2.position, Quaternion.identity);

        Robo1.Configurar(sessao.robo1, sessao.cor1, controles.FindActionMap("Jogador1"), Robo2);
        Robo2.Configurar(sessao.robo2, sessao.cor2, controles.FindActionMap("Jogador2"), Robo1);
        Debug.Log($"Robo1: pos {Robo1.transform.position}, filhos {Robo1.transform.childCount}, renderers {Robo1.GetComponentsInChildren<Renderer>().Length}, escala {Robo1.transform.localScale}");
        Robo1.CaiuDoCenario += OnCaiu;
        Robo2.CaiuDoCenario += OnCaiu;

        SceneManager.LoadScene("GUI", LoadSceneMode.Additive);
        rodando = true;
    }

    void OnCaiu(RobotController perdedor)
    {
        if (!rodando) return;
        rodando = false;

        if (perdedor == Robo1) VitoriasP2++;
        else VitoriasP1++;

        PlacarMudou?.Invoke(VitoriasP1, VitoriasP2);
        StartCoroutine(ProximoRound());
    }

    IEnumerator ProximoRound()
    {
        yield return new WaitForSeconds(2f);

        if (VitoriasP1 == 2 || VitoriasP2 == 2)
        {
            SessaoJogo.Instancia.vencedor = VitoriasP1 == 2 ? 1 : 2;
            SceneManager.LoadScene("Vitoria");
            yield break;
        }

        Robo1.Reposicionar(spawnP1.position);
        Robo2.Reposicionar(spawnP2.position);
        rodando = true;
    }
}