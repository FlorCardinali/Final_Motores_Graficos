using UnityEngine;

public class Moneda : Obstaculo
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameObject.SetActive(false);
    }
}
