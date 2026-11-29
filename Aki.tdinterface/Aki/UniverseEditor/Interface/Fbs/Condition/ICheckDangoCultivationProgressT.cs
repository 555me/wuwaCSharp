namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDangoCultivationProgressT
{
	public ECondition Type { get; set; }

	public ICountDangoOverTargetLevelT CheckType { get; set; }

	public ICheckDangoCultivationProgressT()
	{
		Type = ECondition.CompareVar;
		CheckType = null;
	}
}
