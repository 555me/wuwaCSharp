public class EcologyMode : PerformModeBase
{
	public EcologyMode(EPerformMode mode, BasePerformComponent performComp, PerformMachine machine)
		: base(mode, performComp, machine)
	{
	}

	public override bool CheckEnter()
	{
		return CachePerformAction.Size > 0;
	}

	public override bool CheckExit()
	{
		if (!Machine.Modes[EPerformMode.Plot].CheckEnter() && !Machine.Modes[EPerformMode.Action].CheckEnter())
		{
			return CachePerformAction.Size == 0;
		}
		return true;
	}
}
