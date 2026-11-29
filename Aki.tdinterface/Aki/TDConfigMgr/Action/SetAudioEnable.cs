using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetAudioEnable : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetAudioEnable? FbInstance;

	protected SetAudioEnable_SetValue? PocoInterface;

	private IRoleSceneVoice _AudioTypeCache;

	private bool _AudioTypeInited;

	public virtual EAudioEnableType SetAudioEnableType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetAudioEnableType;
			}
			if (PocoInterface == null)
			{
				return EAudioEnableType.Enable;
			}
			return PocoInterface.SetAudioEnableType;
		}
		set
		{
			GetOrCreatePoco().SetAudioEnableType = value;
		}
	}

	public virtual IRoleSceneVoice AudioType
	{
		get
		{
			if (_AudioTypeInited)
			{
				return _AudioTypeCache;
			}
			_AudioTypeInited = true;
			if (FbInstance != null)
			{
				_AudioTypeCache = IRoleSceneVoice.Create(FbInstance.AudioType);
			}
			else
			{
				_AudioTypeCache = PocoInterface?.AudioType;
			}
			return _AudioTypeCache;
		}
		set
		{
			GetOrCreatePoco().AudioType = value;
			_AudioTypeInited = false;
		}
	}

	private SetAudioEnable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetAudioEnable 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetAudioEnable_SetValue());
	}

	public static SetAudioEnable Create(Aki.TDConfigMgr.Action.Fb.SetAudioEnable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetAudioEnable
		{
			FbInstance = instance
		};
	}

	public static SetAudioEnable CreateFromSetValue(SetAudioEnable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetAudioEnable
		{
			PocoInterface = value
		};
	}

	public SetAudioEnable_SetValue ToSetValue()
	{
		return new SetAudioEnable_SetValue
		{
			SetAudioEnableType = SetAudioEnableType,
			AudioType = AudioType
		};
	}
}
