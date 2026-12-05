public class NpcPerformAiControlState : NpcPerformBaseState
{
	public NpcPerformAiControlState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}
}
