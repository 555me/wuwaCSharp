using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAudioRangeConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAudioRangeConfig? FbInstance;

	protected IAudioRangeConfig_SetValue? PocoInterface;

	public virtual string LeaveAkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeaveAkEvent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.LeaveAkEvent;
		}
		set
		{
			GetOrCreatePoco().LeaveAkEvent = value;
		}
	}

	private IAudioRangeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAudioRangeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAudioRangeConfig_SetValue());
	}

	public static IAudioRangeConfig Create(Aki.TDConfigMgr.Component.Fb.IAudioRangeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAudioRangeConfig
		{
			FbInstance = instance
		};
	}

	public static IAudioRangeConfig CreateFromSetValue(IAudioRangeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAudioRangeConfig
		{
			PocoInterface = value
		};
	}

	public IAudioRangeConfig_SetValue ToSetValue()
	{
		return new IAudioRangeConfig_SetValue
		{
			LeaveAkEvent = LeaveAkEvent
		};
	}
}
