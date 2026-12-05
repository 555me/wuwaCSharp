using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepBattle : IKurotatoConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepBattle? FbInstance;

	protected new IKurotatoConditionStepBattle_SetValue? PocoInterface;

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

	private IKurotatoConditionStepBattle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoConditionStepBattle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepBattle_SetValue());
	}

	public static IKurotatoConditionStepBattle Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepBattle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepBattle
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepBattle CreateFromSetValue(IKurotatoConditionStepBattle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepBattle
		{
			PocoInterface = value
		};
	}

	public new IKurotatoConditionStepBattle_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepBattle_SetValue
		{
			Type = Type
		};
	}
}
