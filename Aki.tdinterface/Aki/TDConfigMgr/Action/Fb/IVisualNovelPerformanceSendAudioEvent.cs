using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceSendAudioEvent : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceSendAudioEvent Instance;

	public override EVisualNovelPerformanceType Type => (EVisualNovelPerformanceType)Instance.Type;

	public override float? StartTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartTime;
		}
	}

	public virtual string AudioEvent => Instance.AudioEvent;

	public virtual float? EndFadeOutTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.EndFadeOutTime;
		}
	}

	public virtual bool? IsNotCountTimeAndNotInterrupted
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsNotCountTimeAndNotInterrupted;
		}
	}

	public virtual bool? SkipOnUltraFastForward
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.SkipOnUltraFastForward;
		}
	}

	public static IVisualNovelPerformanceSendAudioEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceSendAudioEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceSendAudioEvent
		{
			Instance = instance.Value
		};
	}
}
