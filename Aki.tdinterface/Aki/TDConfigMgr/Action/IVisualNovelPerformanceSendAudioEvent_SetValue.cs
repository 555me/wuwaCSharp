namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceSendAudioEvent_SetValue
{
	public EVisualNovelPerformanceType Type;

	public float? StartTime;

	public string AudioEvent;

	public float? EndFadeOutTime;

	public bool? IsNotCountTimeAndNotInterrupted;

	public bool? SkipOnUltraFastForward;
}
