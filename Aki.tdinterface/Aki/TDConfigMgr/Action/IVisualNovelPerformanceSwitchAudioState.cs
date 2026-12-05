using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceSwitchAudioState : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceSwitchAudioState? FbInstance;

	protected new IVisualNovelPerformanceSwitchAudioState_SetValue? PocoInterface;

	private IAudioState _AudioStateCache;

	private bool _AudioStateInited;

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

	public virtual IAudioState AudioState
	{
		get
		{
			if (_AudioStateInited)
			{
				return _AudioStateCache;
			}
			_AudioStateInited = true;
			if (FbInstance != null)
			{
				_AudioStateCache = IAudioState.Create(FbInstance.AudioState);
			}
			else
			{
				_AudioStateCache = PocoInterface?.AudioState;
			}
			return _AudioStateCache;
		}
		set
		{
			GetOrCreatePoco().AudioState = value;
			_AudioStateInited = false;
		}
	}

	private IVisualNovelPerformanceSwitchAudioState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceSwitchAudioState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceSwitchAudioState_SetValue());
	}

	public static IVisualNovelPerformanceSwitchAudioState Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceSwitchAudioState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceSwitchAudioState
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceSwitchAudioState CreateFromSetValue(IVisualNovelPerformanceSwitchAudioState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceSwitchAudioState
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformanceSwitchAudioState_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceSwitchAudioState_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			AudioState = AudioState
		};
	}
}
