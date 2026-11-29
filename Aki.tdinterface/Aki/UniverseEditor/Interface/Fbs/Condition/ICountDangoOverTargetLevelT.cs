namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICountDangoOverTargetLevelT
{
	public ECheckDangoCultivationProgressType Type { get; set; }

	public int TargetNumber { get; set; }

	public int TargetLevel { get; set; }

	public ICountDangoOverTargetLevelT()
	{
		Type = ECheckDangoCultivationProgressType.CountDangoOverTargetLevel;
		TargetNumber = 0;
		TargetLevel = 0;
	}
}
