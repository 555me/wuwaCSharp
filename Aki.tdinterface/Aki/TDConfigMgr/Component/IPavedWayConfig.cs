using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPavedWayConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IPavedWayConfig? FbInstance;

	protected IPavedWayConfig_SetValue? PocoInterface;

	public virtual bool AutoSprint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoSprint;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.AutoSprint;
		}
		set
		{
			GetOrCreatePoco().AutoSprint = value;
		}
	}

	private IPavedWayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPavedWayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPavedWayConfig_SetValue());
	}

	public static IPavedWayConfig Create(Aki.TDConfigMgr.Component.Fb.IPavedWayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPavedWayConfig
		{
			FbInstance = instance
		};
	}

	public static IPavedWayConfig CreateFromSetValue(IPavedWayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPavedWayConfig
		{
			PocoInterface = value
		};
	}

	public IPavedWayConfig_SetValue ToSetValue()
	{
		return new IPavedWayConfig_SetValue
		{
			AutoSprint = AutoSprint
		};
	}
}
