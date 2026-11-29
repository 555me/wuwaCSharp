namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareFishingTechLevelT
{
	public ECondition Type { get; set; }

	public int TechId { get; set; }

	public ECompare Compare { get; set; }

	public int TechLevel { get; set; }

	public ICompareFishingTechLevelT()
	{
		Type = ECondition.CompareVar;
		TechId = 0;
		Compare = ECompare.Eq;
		TechLevel = 0;
	}
}
