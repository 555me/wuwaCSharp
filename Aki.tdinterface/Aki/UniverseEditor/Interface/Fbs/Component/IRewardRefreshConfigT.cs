namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRewardRefreshConfigT
{
	public TRefreshConditionUnion RefreshCondition { get; set; }

	public TRefreshRuleUnion RefreshType { get; set; }

	public int MaxCount { get; set; }

	public byte NullMask { get; set; }

	public IRewardRefreshConfigT()
	{
		RefreshCondition = null;
		RefreshType = null;
		MaxCount = 0;
		NullMask = 0;
	}
}
