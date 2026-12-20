using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeConditionStepChestReward : ISurvivorsRougeConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepChestReward? FbInstance;

	protected new ISurvivorsRougeConditionStepChestReward_SetValue? PocoInterface;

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

	private ISurvivorsRougeConditionStepChestReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeConditionStepChestReward_SetValue());
	}

	public static ISurvivorsRougeConditionStepChestReward Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepChestReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepChestReward
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeConditionStepChestReward CreateFromSetValue(ISurvivorsRougeConditionStepChestReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepChestReward
		{
			PocoInterface = value
		};
	}

	public new ISurvivorsRougeConditionStepChestReward_SetValue ToSetValue()
	{
		return new ISurvivorsRougeConditionStepChestReward_SetValue
		{
			Type = Type
		};
	}
}
