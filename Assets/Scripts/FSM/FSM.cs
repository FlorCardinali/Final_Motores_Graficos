public class FSM
{
    public IPlayerState CurrentState { get; private set; }
    public CorrerState CorrerState { get; private set; }
    public SaltarState SaltarState { get; private set; }
    public AgacharseState AgacharseState { get; private set; }
    public MuerteState MuerteState { get; private set; }

    public FSM(PlayerController player)
    {
        CorrerState = new CorrerState(player);
        SaltarState = new SaltarState(player);
        AgacharseState = new AgacharseState(player);
        MuerteState = new MuerteState(player);
    }

    public void Initialize(IPlayerState State)
    {
        CurrentState = State;
        CurrentState.Enter();
    }

    public void ChangeState(IPlayerState newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}