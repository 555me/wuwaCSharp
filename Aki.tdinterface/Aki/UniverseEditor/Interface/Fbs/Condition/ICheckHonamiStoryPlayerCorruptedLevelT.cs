namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryPlayerCorruptedLevelT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int Level { get; set; }

	public ICheckHonamiStoryPlayerCorruptedLevelT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		Level = 0;
	}
}
