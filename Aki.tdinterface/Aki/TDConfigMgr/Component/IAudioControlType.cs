using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAudioControlType
{
	protected Aki.TDConfigMgr.Component.Fb.IAudioControlType? FbInstance;

	protected IAudioControlType_SetValue? PocoInterface;

	public virtual EAudioControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAudioControlType.Gramophone;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAudioControlType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAudioControlType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAudioControlType_SetValue());
	}

	public static IAudioControlType Create(Aki.TDConfigMgr.Component.Fb.IAudioControlType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAudioControlType
		{
			FbInstance = instance
		};
	}

	public static IAudioControlType CreateFromSetValue(IAudioControlType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAudioControlType
		{
			PocoInterface = value
		};
	}

	public IAudioControlType_SetValue ToSetValue()
	{
		return new IAudioControlType_SetValue
		{
			Type = Type
		};
	}
}
