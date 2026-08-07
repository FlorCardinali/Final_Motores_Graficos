using UnityEngine;

public class SaltarState : IPlayerState
{
    private PlayerController player;

    public SaltarState(PlayerController playerController)
    {
        player = playerController;
    }

    public void Enter()
    {
        Debug.Log("Estado saltar");
        player.gameObject.layer = LayerMask.NameToLayer("PlayerSaltar");
        player.anim.SetTrigger("t_saltar");
        player.AplicarFuerzaSalto();
    }

    public void Update()
    {
        if (player.EstaEnElSuelo())
        {
           
            Debug.Log("CAMBIOOOOO");
            player.fsm.ChangeState(player.fsm.CorrerState);
        }
    }

    public void Exit()
    {
    }
}