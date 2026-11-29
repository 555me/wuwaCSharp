namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshOnHostInteractT
{
	public ERewardDropType Type { get; set; }

	public IRefreshOnHostInteractT()
	{
		Type = ERewardDropType.Death;
	}
}
