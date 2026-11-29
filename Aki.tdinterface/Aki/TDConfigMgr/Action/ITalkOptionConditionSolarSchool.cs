using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionConditionSolarSchool : ITalkOptionConditionSystemConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionConditionSolarSchool? FbInstance;

	protected new ITalkOptionConditionSolarSchool_SetValue? PocoInterface;

	public override ETalkOptionConditionSystem Type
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

	public virtual int ConditionGroupId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ConditionGroupId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ConditionGroupId;
		}
		set
		{
			GetOrCreatePoco().ConditionGroupId = value;
		}
	}

	private ITalkOptionConditionSolarSchool_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionConditionSolarSchool 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionConditionSolarSchool_SetValue());
	}

	public static ITalkOptionConditionSolarSchool Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionConditionSolarSchool? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionConditionSolarSchool
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionConditionSolarSchool CreateFromSetValue(ITalkOptionConditionSolarSchool_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionConditionSolarSchool
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionConditionSolarSchool_SetValue ToSetValue()
	{
		return new ITalkOptionConditionSolarSchool_SetValue
		{
			Type = Type,
			ConditionGroupId = ConditionGroupId
		};
	}
}
