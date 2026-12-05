using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerConditionStepBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepBase? FbInstance;

	protected IRoleTowerConditionStepBase_SetValue? PocoInterface;

	public virtual ERoleTowerConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERoleTowerConditionStep.Prepare;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRoleTowerConditionStepBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerConditionStepBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerConditionStepBase_SetValue());
	}

	public static IRoleTowerConditionStepBase Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepBase
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerConditionStepBase CreateFromSetValue(IRoleTowerConditionStepBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepBase
		{
			PocoInterface = value
		};
	}

	public IRoleTowerConditionStepBase_SetValue ToSetValue()
	{
		return new IRoleTowerConditionStepBase_SetValue
		{
			Type = Type
		};
	}
}
