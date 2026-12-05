namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformancePortraitEffectT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public int WhoId { get; set; }

	public EVisualNovelPortraitEffectType EffectType { get; set; }

	public EVisualNovelAmplitude Amplitude { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformancePortraitEffectT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		WhoId = 0;
		EffectType = EVisualNovelPortraitEffectType.Jump;
		Amplitude = EVisualNovelAmplitude.Small;
		NullMask = 0;
	}
}
