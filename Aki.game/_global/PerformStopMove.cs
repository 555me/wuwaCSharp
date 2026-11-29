public class PerformStopMove : PerformActionBase
{
	public PerformStopMove()
		: base(EPerformAction.StopMove)
	{
	}

	protected override void OnExecute()
	{
		if (((EntityComponent)PerformComp).Entity.GetComponent<BaseCharacterComponent>() == null)
		{
			FinishExecute();
			return;
		}
		CharacterPatrolComponent component = ((EntityComponent)PerformComp).Entity.GetComponent<CharacterPatrolComponent>();
		if (component == null)
		{
			FinishExecute();
			return;
		}
		EStopMoveMethod? method = ((IStopMoveParams)Param).Method;
		if (method.HasValue && method.GetValueOrDefault() == EStopMoveMethod.Pause)
		{
			component.PausePatrol(((IStopMoveParams)Param).SplineId, ((IStopMoveParams)Param).Context);
		}
		else
		{
			component.StopPatrol(((IStopMoveParams)Param).SplineId);
		}
		FinishExecute();
	}
}
