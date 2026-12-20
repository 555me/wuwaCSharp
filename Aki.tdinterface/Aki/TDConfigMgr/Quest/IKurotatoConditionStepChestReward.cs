using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepChestReward : IKurotatoConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepChestReward? FbInstance;

	protected new IKurotatoConditionStepChestReward_SetValue? PocoInterface;

	public override EKurotatoConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EKurotatoConditionStep.Prepare;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IKurotatoConditionStepChestReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepChestReward_SetValue());
	}

	public static IKurotatoConditionStepChestReward Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepChestReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepChestReward
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepChestReward CreateFromSetValue(IKurotatoConditionStepChestReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepChestReward
		{
			PocoInterface = value
		};
	}

	public new IKurotatoConditionStepChestReward_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepChestReward_SetValue
		{
			Type = Type
		};
	}
}
