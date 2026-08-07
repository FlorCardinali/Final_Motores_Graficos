using UnityEngine;
using UnityEngine.InputSystem;

public class AgacharseState : IPlayerState
{
    private PlayerController player;

    public AgacharseState(PlayerController playerController)
    {
        player = playerController;
    }

    public void Enter()
    {
        Debug.Log("Estado agacharse");
        player.AchicarColision();
        player.gameObject.layer = LayerMask.NameToLayer("PlayerAgacharse");
        player.anim.SetTrigger("t_agacharse");
    }

    public void Update()
    {
        if (player.playerInput.actions["Agacharse"].WasReleasedThisFrame())
        {
            player.fsm.ChangeState(player.fsm.CorrerState);
        }
    }

    public void Exit()
    {
        player.RestaurarColision();
    }
}