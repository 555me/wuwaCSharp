using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepUpgradeReward : IKurotatoConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepUpgradeReward? FbInstance;

	protected new IKurotatoConditionStepUpgradeReward_SetValue? PocoInterface;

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

	private IKurotatoConditionStepUpgradeReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoConditionStepUpgradeReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepUpgradeReward_SetValue());
	}

	public static IKurotatoConditionStepUpgradeReward Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepUpgradeReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepUpgradeReward
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepUpgradeReward CreateFromSetValue(IKurotatoConditionStepUpgradeReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepUpgradeReward
		{
			PocoInterface = value
		};
	}

	public new IKurotatoConditionStepUpgradeReward_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepUpgradeReward_SetValue
		{
			Type = Type
		};
	}
}
