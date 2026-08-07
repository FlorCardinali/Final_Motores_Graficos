using UnityEngine;

public class Obstaculo : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidad = 6f;
    public float limiteIzquierdo = -15f;

    void Update()
    {
        if (!Spawner.juegoActivo) return;

        transform.Translate(Vector3.left * velocidad * Time.deltaTime);

        if (transform.position.x < limiteIzquierdo)
        {
            gameObject.SetActive(false); 
        }
    }
}