public class PerformModeBase
{
	public readonly EPerformMode Mode;

	protected readonly BasePerformComponent PerformComp;

	protected readonly PerformMachine Machine;

	protected readonly Deque<IPerformActionBase> CachePerformAction = new Deque<IPerformActionBase>(4);

	public PerformModeBase(EPerformMode mode, BasePerformComponent performComp, PerformMachine machine)
	{
		Mode = mode;
		PerformComp = performComp;
		Machine = machine;
	}

	public void PushAction(IPerformActionBase actionInfo, bool bRestore)
	{
		if (bRestore)
		{
			CachePerformAction.AddFront(actionInfo);
		}
		else
		{
			CachePerformAction.AddRear(actionInfo);
		}
	}

	public IPerformActionBase? PopAction()
	{
		if (CachePerformAction.Size == 0)
		{
			return null;
		}
		return CachePerformAction.RemoveFront();
	}

	public virtual bool CheckEnter()
	{
		return false;
	}

	public virtual bool CheckExit()
	{
		return false;
	}

	public void Clear()
	{
		CachePerformAction.Clear();
	}
}
