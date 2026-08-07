using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Componentes de UI")]
    public TextMeshProUGUI textoDistancia; 
    public TextMeshProUGUI textoMonedas; 

    [Header("Configuracion")]
    public float multiplicadorDistancia = 10f;

    private int monedas = 0;
    private float distanciaActual = 0f;
    private bool juegoActivo = true;
    

    private void OnEnable()
    {
        PlayerController.OnPlayerSeMurio += DetenerContador;
        PlayerController.OnMoneda += SumarMoneda;
    }

    private void OnDisable()
    {
        PlayerController.OnPlayerSeMurio -= DetenerContador;
        PlayerController.OnMoneda -= SumarMoneda;
    }

    void Update()
    {
        if (!juegoActivo) return;

        textoMonedas.text = monedas.ToString();

        distanciaActual += Time.deltaTime * multiplicadorDistancia;
        if (textoDistancia != null)
        {
            textoDistancia.text = Mathf.FloorToInt(distanciaActual).ToString() + " m";
        }
    }

    private void DetenerContador()
    {
        juegoActivo = false;
    }

    //ta publico por el boton
    public void RestartGame()
    {
        textoMonedas.text = "0";
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SumarMoneda() {
        monedas++;
    }

}