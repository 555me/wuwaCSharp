using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITriggerCountConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ITriggerCountConfig? FbInstance;

	protected ITriggerCountConfig_SetValue? PocoInterface;

	public virtual int TriggerCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TriggerCount;
		}
		set
		{
			GetOrCreatePoco().TriggerCount = value;
		}
	}

	public virtual float TriggerInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerInterval;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TriggerInterval;
		}
		set
		{
			GetOrCreatePoco().TriggerInterval = value;
		}
	}

	private ITriggerCountConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggerCountConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggerCountConfig_SetValue());
	}

	public static ITriggerCountConfig Create(Aki.TDConfigMgr.Component.Fb.ITriggerCountConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggerCountConfig
		{
			FbInstance = instance
		};
	}

	public static ITriggerCountConfig CreateFromSetValue(ITriggerCountConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggerCountConfig
		{
			PocoInterface = value
		};
	}

	public ITriggerCountConfig_SetValue ToSetValue()
	{
		return new ITriggerCountConfig_SetValue
		{
			TriggerCount = TriggerCount,
			TriggerInterval = TriggerInterval
		};
	}
}
