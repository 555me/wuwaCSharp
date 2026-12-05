using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepBase? FbInstance;

	protected IKurotatoConditionStepBase_SetValue? PocoInterface;

	public virtual EKurotatoConditionStep Type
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

	private IKurotatoConditionStepBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoConditionStepBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepBase_SetValue());
	}

	public static IKurotatoConditionStepBase Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepBase
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepBase CreateFromSetValue(IKurotatoConditionStepBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepBase
		{
			PocoInterface = value
		};
	}

	public IKurotatoConditionStepBase_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepBase_SetValue
		{
			Type = Type
		};
	}
}
