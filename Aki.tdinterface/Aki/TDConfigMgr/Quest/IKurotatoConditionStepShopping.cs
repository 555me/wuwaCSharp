using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepShopping : IKurotatoConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepShopping? FbInstance;

	protected new IKurotatoConditionStepShopping_SetValue? PocoInterface;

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

	private IKurotatoConditionStepShopping_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoConditionStepShopping 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepShopping_SetValue());
	}

	public static IKurotatoConditionStepShopping Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepShopping? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepShopping
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepShopping CreateFromSetValue(IKurotatoConditionStepShopping_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepShopping
		{
			PocoInterface = value
		};
	}

	public new IKurotatoConditionStepShopping_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepShopping_SetValue
		{
			Type = Type
		};
	}
}
