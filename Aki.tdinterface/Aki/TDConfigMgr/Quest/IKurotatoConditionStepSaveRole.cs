using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepSaveRole : IKurotatoConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepSaveRole? FbInstance;

	protected new IKurotatoConditionStepSaveRole_SetValue? PocoInterface;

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

	private IKurotatoConditionStepSaveRole_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoConditionStepSaveRole 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepSaveRole_SetValue());
	}

	public static IKurotatoConditionStepSaveRole Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepSaveRole? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepSaveRole
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepSaveRole CreateFromSetValue(IKurotatoConditionStepSaveRole_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepSaveRole
		{
			PocoInterface = value
		};
	}

	public new IKurotatoConditionStepSaveRole_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepSaveRole_SetValue
		{
			Type = Type
		};
	}
}
