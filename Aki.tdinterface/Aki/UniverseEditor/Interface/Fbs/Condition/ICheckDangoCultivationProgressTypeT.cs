namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDangoCultivationProgressTypeT
{
	public ECheckDangoCultivationProgressType Type { get; set; }

	public ICheckDangoCultivationProgressTypeT()
	{
		Type = ECheckDangoCultivationProgressType.CountDangoOverTargetLevel;
	}
}
