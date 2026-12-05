using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepEnd : IKurotatoConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepEnd? FbInstance;

	protected new IKurotatoConditionStepEnd_SetValue? PocoInterface;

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

	private IKurotatoConditionStepEnd_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoConditionStepEnd 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepEnd_SetValue());
	}

	public static IKurotatoConditionStepEnd Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepEnd? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepEnd
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepEnd CreateFromSetValue(IKurotatoConditionStepEnd_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepEnd
		{
			PocoInterface = value
		};
	}

	public new IKurotatoConditionStepEnd_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepEnd_SetValue
		{
			Type = Type
		};
	}
}
