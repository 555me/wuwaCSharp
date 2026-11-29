using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrapDefenseConditionStepReward : ITrapDefenseConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepReward? FbInstance;

	protected new ITrapDefenseConditionStepReward_SetValue? PocoInterface;

	public override ETrapDefenseConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrapDefenseConditionStep.Reward;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITrapDefenseConditionStepReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefenseConditionStepReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefenseConditionStepReward_SetValue());
	}

	public static ITrapDefenseConditionStepReward Create(Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepReward
		{
			FbInstance = instance
		};
	}

	public static ITrapDefenseConditionStepReward CreateFromSetValue(ITrapDefenseConditionStepReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepReward
		{
			PocoInterface = value
		};
	}

	public new ITrapDefenseConditionStepReward_SetValue ToSetValue()
	{
		return new ITrapDefenseConditionStepReward_SetValue
		{
			Type = Type
		};
	}
}
