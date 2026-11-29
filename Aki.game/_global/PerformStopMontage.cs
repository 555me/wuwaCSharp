public class PerformStopMontage : PerformActionBase
{
	public PerformStopMontage()
		: base(EPerformAction.StopMontage)
	{
	}

	protected override void OnExecute()
	{
		((EntityComponent)PerformComp).Entity.GetComponent<BaseAnimationComponent>()?.GetMontageManager(Group).StopMontage(Param as IStopMontageParam);
		FinishExecute();
	}
}
