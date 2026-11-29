namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceSwitchAudioStateT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public IAudioStateT AudioState { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceSwitchAudioStateT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		AudioState = null;
		NullMask = 0;
	}
}
