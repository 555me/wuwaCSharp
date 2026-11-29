namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformancePlayScreenEffectT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public TVisualNovelPlayScreenEffectConfigUnion EffectConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformancePlayScreenEffectT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		EffectConfig = null;
		NullMask = 0;
	}
}
