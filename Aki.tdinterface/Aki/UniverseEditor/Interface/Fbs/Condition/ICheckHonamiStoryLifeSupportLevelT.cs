namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryLifeSupportLevelT
{
	public ECondition Type { get; set; }

	public int ActivityId { get; set; }

	public ECompare Compare { get; set; }

	public int Level { get; set; }

	public ICheckHonamiStoryLifeSupportLevelT()
	{
		Type = ECondition.CompareVar;
		ActivityId = 0;
		Compare = ECompare.Eq;
		Level = 0;
	}
}
