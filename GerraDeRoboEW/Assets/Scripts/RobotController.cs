using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class RobotController : MonoBehaviour
{
    public event Action<RobotController, float> RecargaMudou;
    public event Action<RobotController, int> MoedasMudaram;
    public event Action<RobotController> CaiuDoCenario;

    public RoboData dados;

    RobotController inimigo;
    Rigidbody rb;
    Animator anim;
    InputAction andar, acao;
    int moedas;
    float tempoDesdeUso;
    bool caiu;

    float MultiplicadorMoedas => 1f + moedas * 0.09f;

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
            LimparModelo(modelo);

            anim = modelo.GetComponentInChildren<Animator>();
            if (anim != null) anim.applyRootMotion = false;

            foreach (var r in modelo.GetComponentsInChildren<Renderer>())
                r.material.SetColor("_BaseColor", cor);
        }

        transform.localScale = Vector3.one * dados.escala;
        rb.mass = dados.massa;

        andar = mapa.FindAction("Andar");
        acao = mapa.FindAction("Acao");
        acao.performed += OnAcao;

        tempoDesdeUso = dados.tempoRecarga;
    }

    // Mantém a parte visual e a animação. Remove câmeras, scripts e física do template.
    void LimparModelo(GameObject modelo)
    {
        foreach (var c in modelo.GetComponentsInChildren<Component>(true))
        {
            if (c is Transform || c is Renderer || c is MeshFilter || c is Animator) continue;
            Destroy(c);
        }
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

        if (anim != null) anim.SetFloat("Speed", velPlano.magnitude);
    }

    void TentarEmpurrar()
    {
        if (caiu || inimigo == null || dados == null) return;
        if (tempoDesdeUso < dados.tempoRecarga) return;

        tempoDesdeUso = 0f; // a barra esvazia sempre que a força é usada

        Vector3 diferenca = inimigo.transform.position - transform.position;
        diferenca.y = 0f;
        float distancia = diferenca.magnitude;

        if (distancia > dados.alcanceEmpurrao) return; // errou: a barra já esvaziou

        float perto = 1f - distancia / dados.alcanceEmpurrao;
        float forca = dados.forcaEmpurrao * Mathf.Lerp(0.3f, 1f, perto) * MultiplicadorMoedas;

        Vector3 direcao = (transform.forward + Vector3.up * 0.8f).normalized;
        inimigo.Empurrado(direcao * forca);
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