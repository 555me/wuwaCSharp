using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerConditionStepBattle : IRoleTowerConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepBattle? FbInstance;

	protected new IRoleTowerConditionStepBattle_SetValue? PocoInterface;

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

	private IRoleTowerConditionStepBattle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerConditionStepBattle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerConditionStepBattle_SetValue());
	}

	public static IRoleTowerConditionStepBattle Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepBattle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepBattle
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerConditionStepBattle CreateFromSetValue(IRoleTowerConditionStepBattle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepBattle
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerConditionStepBattle_SetValue ToSetValue()
	{
		return new IRoleTowerConditionStepBattle_SetValue
		{
			Type = Type
		};
	}
}
