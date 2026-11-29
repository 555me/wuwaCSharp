namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceActivityActionT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public IVisualNovelActivityActionSolarSchoolT ActivityActionConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceActivityActionT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		ActivityActionConfig = null;
		NullMask = 0;
	}
}
