namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceBaseT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceBaseT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		NullMask = 0;
	}
}
