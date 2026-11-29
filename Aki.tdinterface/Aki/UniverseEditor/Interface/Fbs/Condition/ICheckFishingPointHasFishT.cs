namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckFishingPointHasFishT
{
	public ECondition Type { get; set; }

	public bool HasFish { get; set; }

	public ICheckFishingPointHasFishT()
	{
		Type = ECondition.CompareVar;
		HasFish = false;
	}
}
