using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollGrabInfiniteStageConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDollGrabInfiniteStageConfig? FbInstance;

	protected IDollGrabInfiniteStageConfig_SetValue? PocoInterface;

	private IDollGrabStageAudioState _AudioStateCache;

	private bool _AudioStateInited;

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual IDollGrabStageAudioState? AudioState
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
				_AudioStateCache = IDollGrabStageAudioState.Create(FbInstance.AudioState);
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

	private IDollGrabInfiniteStageConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrabInfiniteStageConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrabInfiniteStageConfig_SetValue());
	}

	public static IDollGrabInfiniteStageConfig Create(Aki.TDConfigMgr.Component.Fb.IDollGrabInfiniteStageConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrabInfiniteStageConfig
		{
			FbInstance = instance
		};
	}

	public static IDollGrabInfiniteStageConfig CreateFromSetValue(IDollGrabInfiniteStageConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrabInfiniteStageConfig
		{
			PocoInterface = value
		};
	}

	public IDollGrabInfiniteStageConfig_SetValue ToSetValue()
	{
		return new IDollGrabInfiniteStageConfig_SetValue
		{
			Duration = Duration,
			AudioState = AudioState
		};
	}
}
