using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceSendAudioEvent : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceSendAudioEvent? FbInstance;

	protected new IVisualNovelPerformanceSendAudioEvent_SetValue? PocoInterface;

	public override EVisualNovelPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? StartTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartTime;
			}
			return PocoInterface?.StartTime;
		}
		set
		{
			GetOrCreatePoco().StartTime = value;
		}
	}

	public virtual string AudioEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AudioEvent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AudioEvent;
		}
		set
		{
			GetOrCreatePoco().AudioEvent = value;
		}
	}

	public virtual float? EndFadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndFadeOutTime;
			}
			return PocoInterface?.EndFadeOutTime;
		}
		set
		{
			GetOrCreatePoco().EndFadeOutTime = value;
		}
	}

	public virtual bool? IsNotCountTimeAndNotInterrupted
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNotCountTimeAndNotInterrupted;
			}
			return PocoInterface?.IsNotCountTimeAndNotInterrupted;
		}
		set
		{
			GetOrCreatePoco().IsNotCountTimeAndNotInterrupted = value;
		}
	}

	public virtual bool? SkipOnUltraFastForward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkipOnUltraFastForward;
			}
			return PocoInterface?.SkipOnUltraFastForward;
		}
		set
		{
			GetOrCreatePoco().SkipOnUltraFastForward = value;
		}
	}

	private IVisualNovelPerformanceSendAudioEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceSendAudioEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceSendAudioEvent_SetValue());
	}

	public static IVisualNovelPerformanceSendAudioEvent Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceSendAudioEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceSendAudioEvent
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceSendAudioEvent CreateFromSetValue(IVisualNovelPerformanceSendAudioEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceSendAudioEvent
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformanceSendAudioEvent_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceSendAudioEvent_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			AudioEvent = AudioEvent,
			EndFadeOutTime = EndFadeOutTime,
			IsNotCountTimeAndNotInterrupted = IsNotCountTimeAndNotInterrupted,
			SkipOnUltraFastForward = SkipOnUltraFastForward
		};
	}
}
