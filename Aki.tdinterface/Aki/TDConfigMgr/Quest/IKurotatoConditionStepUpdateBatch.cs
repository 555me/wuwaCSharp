using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKurotatoConditionStepUpdateBatch : IKurotatoConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepUpdateBatch? FbInstance;

	protected new IKurotatoConditionStepUpdateBatch_SetValue? PocoInterface;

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

	private IKurotatoConditionStepUpdateBatch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKurotatoConditionStepUpdateBatch 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKurotatoConditionStepUpdateBatch_SetValue());
	}

	public static IKurotatoConditionStepUpdateBatch Create(Aki.TDConfigMgr.Quest.Fb.IKurotatoConditionStepUpdateBatch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKurotatoConditionStepUpdateBatch
		{
			FbInstance = instance
		};
	}

	public static IKurotatoConditionStepUpdateBatch CreateFromSetValue(IKurotatoConditionStepUpdateBatch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKurotatoConditionStepUpdateBatch
		{
			PocoInterface = value
		};
	}

	public new IKurotatoConditionStepUpdateBatch_SetValue ToSetValue()
	{
		return new IKurotatoConditionStepUpdateBatch_SetValue
		{
			Type = Type
		};
	}
}
