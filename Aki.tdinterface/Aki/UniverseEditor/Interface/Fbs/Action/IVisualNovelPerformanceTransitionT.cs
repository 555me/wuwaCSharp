namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceTransitionT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public IVisualNovelTransitionPerformanceSolarSchoolT TransitionPerformanceConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceTransitionT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		TransitionPerformanceConfig = null;
		NullMask = 0;
	}
}
