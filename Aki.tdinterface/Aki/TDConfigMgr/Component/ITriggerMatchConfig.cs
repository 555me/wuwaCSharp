using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITriggerMatchConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ITriggerMatchConfig? FbInstance;

	protected ITriggerMatchConfig_SetValue? PocoInterface;

	public virtual IEntityMatchConfig EntityMatch
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityMatch;
			}
			return PocoInterface?.EntityMatch;
		}
		set
		{
			GetOrCreatePoco().EntityMatch = value;
		}
	}

	public virtual int? EntityMatchCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityMatchCount;
			}
			return PocoInterface?.EntityMatchCount;
		}
		set
		{
			GetOrCreatePoco().EntityMatchCount = value;
		}
	}

	private ITriggerMatchConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggerMatchConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggerMatchConfig_SetValue());
	}

	public static ITriggerMatchConfig Create(Aki.TDConfigMgr.Component.Fb.ITriggerMatchConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggerMatchConfig
		{
			FbInstance = instance
		};
	}

	public static ITriggerMatchConfig CreateFromSetValue(ITriggerMatchConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggerMatchConfig
		{
			PocoInterface = value
		};
	}

	public ITriggerMatchConfig_SetValue ToSetValue()
	{
		return new ITriggerMatchConfig_SetValue
		{
			EntityMatch = EntityMatch,
			EntityMatchCount = EntityMatchCount
		};
	}
}
