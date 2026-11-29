public class NpcPerformLevelAiControlState : NpcPerformBaseState
{
	public NpcPerformLevelAiControlState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}
}
