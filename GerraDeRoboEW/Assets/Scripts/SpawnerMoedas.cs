using UnityEngine;

public class SpawnerMoedas : MonoBehaviour
{
    public GameObject prefabMoeda;
    public Renderer chao;               // arraste o Plane aqui
    public int maxMoedas = 6;
    public Vector2 intervaloEntreSpawns = new Vector2(2f, 4f);

    float proximo;

    void Start() => proximo = Random.Range(intervaloEntreSpawns.x, intervaloEntreSpawns.y);

    void Update()
    {
        proximo -= Time.deltaTime;
        if (proximo > 0f) return;

        proximo = Random.Range(intervaloEntreSpawns.x, intervaloEntreSpawns.y);

        if (GameObject.FindGameObjectsWithTag("Moeda").Length >= maxMoedas) return;

        Bounds b = chao.bounds;
        float y = b.max.y + 0.5f;
        Vector3 pos = new Vector3(
            Random.Range(b.min.x + 1f, b.max.x - 1f),
            y,
            Random.Range(b.min.z + 1f, b.max.z - 1f));

        Instantiate(prefabMoeda, pos, Quaternion.identity);
    }
}