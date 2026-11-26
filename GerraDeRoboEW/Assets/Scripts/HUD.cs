using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    public TMP_Text placar;
    public Slider barraP1, barraP2;
    public TMP_Text moedasP1, moedasP2;

    void Start()
    {
        var gm = GameManager.Instancia;

        // OBSERVER: a HUD se inscreve nos eventos e reage a eles
        gm.PlacarMudou += AtualizarPlacar;
        gm.Robo1.RecargaMudou += (r, v) => barraP1.value = v;
        gm.Robo2.RecargaMudou += (r, v) => barraP2.value = v;
        gm.Robo1.MoedasMudaram += (r, m) => moedasP1.text = $"Moedas: {m}";
        gm.Robo2.MoedasMudaram += (r, m) => moedasP2.text = $"Moedas: {m}";

        AtualizarPlacar(gm.VitoriasP1, gm.VitoriasP2);
        moedasP1.text = "Moedas: 0";
        moedasP2.text = "Moedas: 0";
    }

    void AtualizarPlacar(int p1, int p2) => placar.text = $"Rounds:  {p1}  x  {p2}";
}