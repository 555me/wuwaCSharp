namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceStopScreenEffectT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public IVisualNovelStopScreenEffectPersistentT EffectConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceStopScreenEffectT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		EffectConfig = null;
		NullMask = 0;
	}
}
