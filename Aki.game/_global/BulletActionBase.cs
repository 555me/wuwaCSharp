public class BulletActionBase
{
	public readonly EBulletAction Type;

	public bool IsInPool;

	public int Index;

	public bool IsFinish;

	public BulletInfo? BulletInfo;

	public BulletActionInfoBase? ActionInfo;

	private readonly Stat? TickStat;

	public BulletActionBase(EBulletAction type)
	{
		Type = type;
		if (BulletConstant.Instance.OpenAllActionStat)
		{
			Stat tickStat = null;
			TickStat = tickStat;
		}
	}

	public void Execute(BulletInfo bulletInfo, BulletActionInfoBase actionInfo)
	{
		BulletInfo = bulletInfo;
		ActionInfo = actionInfo;
		OnExecute();
	}

	protected virtual void OnExecute()
	{
	}

	public void Tick(float delta)
	{
		OnTick(delta);
	}

	protected virtual void OnTick(float delta)
	{
	}

	public virtual void AfterTick(float delta)
	{
	}

	public BulletActionInfoBase? GetActionInfo()
	{
		return ActionInfo;
	}

	public virtual void Clear()
	{
		IsFinish = false;
		BulletInfo = null;
		ActionInfo = null;
	}
}
