public class InterestActionBase
{
	public int Priority;

	[StaticVariableRuleIgnore]
	protected static Vector TmpVector1 = Vector.Create();

	public virtual EInterestActionType Type => EInterestActionType.LookAt;

	public virtual bool IsExclusive => false;

	public virtual void OnEnter(Entity entity, InterestItemBase item)
	{
	}

	public virtual void OnLeave(Entity entity, InterestItemBase item)
	{
	}

	public virtual int GetPriority(Entity entity, InterestItemBase item)
	{
		return 0;
	}
}
