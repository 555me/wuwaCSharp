public class NpcPerformPlotState : NpcPerformBaseState
{
	public NpcPerformPlotState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}
}
