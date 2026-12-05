namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckFishingCageFillingRatioT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int Ratio { get; set; }

	public ICheckFishingCageFillingRatioT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		Ratio = 0;
	}
}
