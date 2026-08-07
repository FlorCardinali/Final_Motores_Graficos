using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [System.Serializable]
    public class ContenedorDeObjetos
    {
        public string nombre;
        public GameObject prefab;
        public Transform[] puntosDeSpawnEspecifico;
        public int cantidadInicial = 4;
        [HideInInspector] public Queue<GameObject> colaObjetos;
    }

    [Header("Config de los contenedores")]
    // Y acá actualizamos el array para que use tu nuevo nombre
    public ContenedorDeObjetos[] contenedores;
   

    [Header("Tiempo spawneo")]
    public float tiempoMin = 1.5f;
    public float tiempoMax = 3f;
    private float timer;

    public static bool juegoActivo = true;

    private void OnEnable()
    {
        juegoActivo = true; 
        PlayerController.OnPlayerSeMurio += FrenarMundo;
    }

    private void OnDisable()
    {
        PlayerController.OnPlayerSeMurio -= FrenarMundo;
    }

    private void FrenarMundo()
    {
        juegoActivo = false; 
    }

    void Start()
    {
        foreach (var contenedor in contenedores)
        {
            contenedor.colaObjetos = new Queue<GameObject>();

            for (int i = 0; i < contenedor.cantidadInicial; i++)
            {
                GameObject obj = Instantiate(contenedor.prefab, transform);
                obj.SetActive(false);
                contenedor.colaObjetos.Enqueue(obj);
            }
        }

        timer = Random.Range(tiempoMin, tiempoMax);
    }

    void Update()
    {
        if (!juegoActivo) return;
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            GenerarObstaculoAleatorio();
            timer = Random.Range(tiempoMin, tiempoMax);
        }
    }

    public void GenerarObstaculoAleatorio()
    {
        int indiceAleatorio = Random.Range(0, contenedores.Length);
        ContenedorDeObjetos contenedorElegido = contenedores[indiceAleatorio];
        GameObject obstaculo = contenedorElegido.colaObjetos.Dequeue();
        if (contenedorElegido.puntosDeSpawnEspecifico.Length > 0)
        {
            int indicePunto = Random.Range(0, contenedorElegido.puntosDeSpawnEspecifico.Length);
            obstaculo.transform.position = contenedorElegido.puntosDeSpawnEspecifico[indicePunto].position;
        }
        obstaculo.SetActive(true);
        contenedorElegido.colaObjetos.Enqueue(obstaculo);
    }
}