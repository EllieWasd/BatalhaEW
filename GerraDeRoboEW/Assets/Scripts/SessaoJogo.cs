using UnityEngine;

public class SessaoJogo : MonoBehaviour
{
    public static SessaoJogo Instancia { get; private set; }

    public RoboData robo1, robo2;
    public Color cor1, cor2;
    public int vencedor;   // 1 ou 2

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }
}