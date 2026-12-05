namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IShowcaseDeliveryRewardT
{
	public int AchievedDollCount { get; set; }

	public int DropId { get; set; }

	public IShowcaseDeliveryRewardT()
	{
		AchievedDollCount = 0;
		DropId = 0;
	}
}
