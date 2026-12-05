using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAudioEventConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAudioEventConfig? FbInstance;

	protected IAudioEventConfig_SetValue? PocoInterface;

	public virtual string? CollectAkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CollectAkEvent;
			}
			return PocoInterface?.CollectAkEvent;
		}
		set
		{
			GetOrCreatePoco().CollectAkEvent = value;
		}
	}

	private IAudioEventConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAudioEventConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAudioEventConfig_SetValue());
	}

	public static IAudioEventConfig Create(Aki.TDConfigMgr.Component.Fb.IAudioEventConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAudioEventConfig
		{
			FbInstance = instance
		};
	}

	public static IAudioEventConfig CreateFromSetValue(IAudioEventConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAudioEventConfig
		{
			PocoInterface = value
		};
	}

	public IAudioEventConfig_SetValue ToSetValue()
	{
		return new IAudioEventConfig_SetValue
		{
			CollectAkEvent = CollectAkEvent
		};
	}
}
