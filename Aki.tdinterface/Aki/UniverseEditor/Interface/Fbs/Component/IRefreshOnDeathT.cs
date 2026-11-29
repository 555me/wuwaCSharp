namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshOnDeathT
{
	public ERewardDropType Type { get; set; }

	public IRefreshOnDeathT()
	{
		Type = ERewardDropType.Death;
	}
}
