public class PlotMode : PerformModeBase
{
	public PlotMode(EPerformMode mode, BasePerformComponent performComp, PerformMachine machine)
		: base(mode, performComp, machine)
	{
	}

	public override bool CheckEnter()
	{
		return PerformComp.IsInPlot;
	}

	public override bool CheckExit()
	{
		if (!PerformComp.IsInPlot)
		{
			return CachePerformAction.Size == 0;
		}
		return false;
	}
}
