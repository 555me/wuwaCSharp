namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerMoraleLevelRangeT
{
	public ECondition Type { get; set; }

	public int MinMoraleLevel { get; set; }

	public int MaxMoraleLevel { get; set; }

	public ICheckPlayerMoraleLevelRangeT()
	{
		Type = ECondition.CompareVar;
		MinMoraleLevel = 0;
		MaxMoraleLevel = 0;
	}
}
