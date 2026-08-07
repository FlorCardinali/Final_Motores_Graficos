using System;
using UnityEngine;

public class MuerteState : IPlayerState
{
    private PlayerController player;

    public MuerteState(PlayerController playerController)
    {
        player = playerController;
    }

    public void Enter()
    {
        Debug.Log("Estado muerte");
        player.anim.SetTrigger("t_muerte");
        player.DetenerMovimiento();
        player.ActivarEfectoDisolucion();
        player.NotificarMuerteJugador();
    }

    public void Update()
    {
       //horrible esto aca vacio.
    }

    public void Exit() { 
        player.RestaurarColision();
    }
}