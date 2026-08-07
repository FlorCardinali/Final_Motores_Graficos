using UnityEngine;
using UnityEngine.InputSystem;

public class CorrerState : IPlayerState
{
    private PlayerController player;

    public CorrerState(PlayerController playerController)
    {
        player = playerController;
    }

    public void Enter()
    {
        Debug.Log("Estado correr");
        player.gameObject.layer = LayerMask.NameToLayer("PlayerCorrer");
        player.anim.SetTrigger("t_correr");
    }

    public void Update()
    {
        if (player.playerInput.actions["Saltar"].triggered)
        {
            player.fsm.ChangeState(player.fsm.SaltarState);
        }
        else if (player.playerInput.actions["Agacharse"].triggered)
        {
            player.fsm.ChangeState(player.fsm.AgacharseState);
        }
    }

    public void Exit() { }
}