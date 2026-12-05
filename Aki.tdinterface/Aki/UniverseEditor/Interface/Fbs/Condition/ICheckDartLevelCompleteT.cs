namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDartLevelCompleteT
{
	public ECondition Type { get; set; }

	public bool IsCompleted { get; set; }

	public int LevelId { get; set; }

	public ICheckDartLevelCompleteT()
	{
		Type = ECondition.CompareVar;
		IsCompleted = false;
		LevelId = 0;
	}
}
