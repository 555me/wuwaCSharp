using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerConditionStepSettle : IRoleTowerConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepSettle? FbInstance;

	protected new IRoleTowerConditionStepSettle_SetValue? PocoInterface;

	public override ERoleTowerConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERoleTowerConditionStep.Prepare;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRoleTowerConditionStepSettle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerConditionStepSettle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerConditionStepSettle_SetValue());
	}

	public static IRoleTowerConditionStepSettle Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepSettle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepSettle
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerConditionStepSettle CreateFromSetValue(IRoleTowerConditionStepSettle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepSettle
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerConditionStepSettle_SetValue ToSetValue()
	{
		return new IRoleTowerConditionStepSettle_SetValue
		{
			Type = Type
		};
	}
}
