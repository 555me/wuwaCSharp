namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshConditionBaseT
{
	public ERewardDropType Type { get; set; }

	public IRefreshConditionBaseT()
	{
		Type = ERewardDropType.Death;
	}
}
