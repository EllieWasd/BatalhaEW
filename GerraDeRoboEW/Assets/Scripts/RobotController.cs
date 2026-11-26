using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class RobotController : MonoBehaviour
{

    public event Action<RobotController, float> RecargaMudou;  // 0 a 1
    public event Action<RobotController, int> MoedasMudaram;
    public event Action<RobotController> CaiuDoCenario;

    public RoboData dados;   // campo que recebe um asset RoboData

    RobotController inimigo;
    Rigidbody rb;
    InputAction andar, acao;
    int moedas;
    float tempoDesdeUso;
    bool caiu;

    float MultiplicadorMoedas => 1f + moedas * 0.05f;  // mais moedas = mais rápido e mais força

    void Awake() => rb = GetComponent<Rigidbody>();

    public void Configurar(RoboData novoDado, Color cor, InputActionMap mapa, RobotController oponente)
    {
        dados = novoDado;
        inimigo = oponente;

       if (dados.modelo != null)
      {
      GameObject modelo = Instantiate(dados.modelo, transform);
      modelo.transform.localPosition = Vector3.zero;
       modelo.transform.localRotation = Quaternion.identity;
      }
        transform.localScale = Vector3.one * dados.escala;
        rb.mass = dados.massa;

        foreach (var r in GetComponentsInChildren<Renderer>())
            r.material.SetColor("_BaseColor", cor); // _BaseColor funciona no URP

        andar = mapa.FindAction("Andar");
        acao = mapa.FindAction("Acao");
        acao.performed += OnAcao;

        tempoDesdeUso = dados.tempoRecarga; // começa pronto
    }

    void OnDestroy()
    {
        if (acao != null) acao.performed -= OnAcao;
    }

    void OnAcao(InputAction.CallbackContext ctx) => TentarEmpurrar();

    void Update()
    {
        if (dados == null) return;

        if (tempoDesdeUso < dados.tempoRecarga)
        {
            tempoDesdeUso += Time.deltaTime;
            RecargaMudou?.Invoke(this, Mathf.Clamp01(tempoDesdeUso / dados.tempoRecarga));
        }

        if (!caiu && transform.position.y < -3f)
        {
            caiu = true;
            CaiuDoCenario?.Invoke(this);
        }
    }

    void FixedUpdate()
    {
        if (dados == null || caiu) return;

        Vector2 entrada = andar.ReadValue<Vector2>();
        Vector3 direcao = new Vector3(entrada.x, 0f, entrada.y);

        if (direcao.sqrMagnitude > 0.01f)
        {
            Quaternion alvo = Quaternion.LookRotation(direcao);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, alvo, 540f * Time.fixedDeltaTime));
        }

        float velocidadeMax = dados.velocidadeInicial * MultiplicadorMoedas;
        Vector3 velPlano = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (velPlano.magnitude < velocidadeMax)
            rb.AddForce(direcao.normalized * dados.aceleracao * MultiplicadorMoedas, ForceMode.Acceleration);
    }

    void TentarEmpurrar()
    {
        if (caiu || inimigo == null || tempoDesdeUso < dados.tempoRecarga) return;

        Vector3 diferenca = inimigo.transform.position - transform.position;
        diferenca.y = 0f;
        float distancia = diferenca.magnitude;

        if (distancia > dados.alcanceEmpurrao) return; // longe demais, não gasta a recarga

        // quanto mais perto, mais forte (de 30% a 100% da força)
        float perto = 1f - distancia / dados.alcanceEmpurrao;
        float forca = dados.forcaEmpurrao * Mathf.Lerp(0.3f, 1f, perto) * MultiplicadorMoedas;

        // para frente (direção do robô) e para cima, formando um arco
        Vector3 direcao = (transform.forward + Vector3.up * 0.8f).normalized;
        inimigo.Empurrado(direcao * forca);

        tempoDesdeUso = 0f;
    }

    public void Empurrado(Vector3 impulso) => rb.AddForce(impulso, ForceMode.Impulse);

    void OnTriggerEnter(Collider outro)
    {
        if (!outro.CompareTag("Moeda")) return;

        moedas++;
        MoedasMudaram?.Invoke(this, moedas);
        Destroy(outro.gameObject);
    }

    public void Reposicionar(Vector3 posicao)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(posicao, Quaternion.identity);
        caiu = false;
        moedas = 0;
        tempoDesdeUso = dados.tempoRecarga;
        MoedasMudaram?.Invoke(this, 0);
        RecargaMudou?.Invoke(this, 1f);
    }
}