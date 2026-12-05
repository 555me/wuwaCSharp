using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAudioTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IAudioTypeBase? FbInstance;

	protected IAudioTypeBase_SetValue? PocoInterface;

	public virtual EAudioType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAudioType.RoleSceneVoice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAudioTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAudioTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAudioTypeBase_SetValue());
	}

	public static IAudioTypeBase Create(Aki.TDConfigMgr.Action.Fb.IAudioTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAudioTypeBase
		{
			FbInstance = instance
		};
	}

	public static IAudioTypeBase CreateFromSetValue(IAudioTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAudioTypeBase
		{
			PocoInterface = value
		};
	}

	public IAudioTypeBase_SetValue ToSetValue()
	{
		return new IAudioTypeBase_SetValue
		{
			Type = Type
		};
	}
}
