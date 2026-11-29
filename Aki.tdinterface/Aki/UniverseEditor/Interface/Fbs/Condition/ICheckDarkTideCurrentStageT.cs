namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDarkTideCurrentStageT
{
	public ECondition Type { get; set; }

	public int StageId { get; set; }

	public ICheckDarkTideCurrentStageT()
	{
		Type = ECondition.CompareVar;
		StageId = 0;
	}
}
