using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeConditionStepBattle : ISurvivorsRougeConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepBattle? FbInstance;

	protected new ISurvivorsRougeConditionStepBattle_SetValue? PocoInterface;

	public override ESurvivorsRougeConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESurvivorsRougeConditionStep.Prepare;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISurvivorsRougeConditionStepBattle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISurvivorsRougeConditionStepBattle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeConditionStepBattle_SetValue());
	}

	public static ISurvivorsRougeConditionStepBattle Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepBattle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepBattle
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeConditionStepBattle CreateFromSetValue(ISurvivorsRougeConditionStepBattle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepBattle
		{
			PocoInterface = value
		};
	}

	public new ISurvivorsRougeConditionStepBattle_SetValue ToSetValue()
	{
		return new ISurvivorsRougeConditionStepBattle_SetValue
		{
			Type = Type
		};
	}
}
