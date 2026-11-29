using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetAudioState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetAudioState? FbInstance;

	protected SetAudioState_SetValue? PocoInterface;

	private IAudioState _AudioConfigCache;

	private bool _AudioConfigInited;

	public virtual IAudioState AudioConfig
	{
		get
		{
			if (_AudioConfigInited)
			{
				return _AudioConfigCache;
			}
			_AudioConfigInited = true;
			if (FbInstance != null)
			{
				_AudioConfigCache = IAudioState.Create(FbInstance.AudioConfig);
			}
			else
			{
				_AudioConfigCache = PocoInterface?.AudioConfig;
			}
			return _AudioConfigCache;
		}
		set
		{
			GetOrCreatePoco().AudioConfig = value;
			_AudioConfigInited = false;
		}
	}

	private SetAudioState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetAudioState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetAudioState_SetValue());
	}

	public static SetAudioState Create(Aki.TDConfigMgr.Action.Fb.SetAudioState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetAudioState
		{
			FbInstance = instance
		};
	}

	public static SetAudioState CreateFromSetValue(SetAudioState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetAudioState
		{
			PocoInterface = value
		};
	}

	public SetAudioState_SetValue ToSetValue()
	{
		return new SetAudioState_SetValue
		{
			AudioConfig = AudioConfig
		};
	}
}
