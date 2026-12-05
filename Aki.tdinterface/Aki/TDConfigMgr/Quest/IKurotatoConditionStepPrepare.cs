using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepPrepare : IKurotatoConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepPrepare? FbInstance;

	protected new IKurotatoConditionStepPrepare_SetValue? PocoInterface;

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

	private IKurotatoConditionStepPrepare_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoConditionStepPrepare 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepPrepare_SetValue());
	}

	public static IKurotatoConditionStepPrepare Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepPrepare? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepPrepare
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepPrepare CreateFromSetValue(IKurotatoConditionStepPrepare_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepPrepare
		{
			PocoInterface = value
		};
	}

	public new IKurotatoConditionStepPrepare_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepPrepare_SetValue
		{
			Type = Type
		};
	}
}
