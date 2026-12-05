namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceSendAudioEventT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public string AudioEvent { get; set; }

	public float EndFadeOutTime { get; set; }

	public bool IsNotCountTimeAndNotInterrupted { get; set; }

	public bool SkipOnUltraFastForward { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceSendAudioEventT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		AudioEvent = null;
		EndFadeOutTime = 0f;
		IsNotCountTimeAndNotInterrupted = false;
		SkipOnUltraFastForward = false;
		NullMask = 0;
	}
}
