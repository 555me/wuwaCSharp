namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckLevelPlayCompleteNumberT
{
	public ECondition Type { get; set; }

	public int LevelId { get; set; }

	public ECompare Compare { get; set; }

	public int Number { get; set; }

	public ICheckLevelPlayCompleteNumberT()
	{
		Type = ECondition.CompareVar;
		LevelId = 0;
		Compare = ECompare.Eq;
		Number = 0;
	}
}
