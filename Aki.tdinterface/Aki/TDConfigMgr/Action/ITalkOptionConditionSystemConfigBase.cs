using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionConditionSystemConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkOptionConditionSystemConfigBase? FbInstance;

	protected ITalkOptionConditionSystemConfigBase_SetValue? PocoInterface;

	public virtual ETalkOptionConditionSystem Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkOptionConditionSystem.SolarSchool;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkOptionConditionSystemConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionConditionSystemConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionConditionSystemConfigBase_SetValue());
	}

	public static ITalkOptionConditionSystemConfigBase Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionConditionSystemConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionConditionSystemConfigBase
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionConditionSystemConfigBase CreateFromSetValue(ITalkOptionConditionSystemConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionConditionSystemConfigBase
		{
			PocoInterface = value
		};
	}

	public ITalkOptionConditionSystemConfigBase_SetValue ToSetValue()
	{
		return new ITalkOptionConditionSystemConfigBase_SetValue
		{
			Type = Type
		};
	}
}
