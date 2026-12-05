using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerConditionStepPrepare : IRoleTowerConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepPrepare? FbInstance;

	protected new IRoleTowerConditionStepPrepare_SetValue? PocoInterface;

	public override ERoleTowerConditionStep Type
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

	private IRoleTowerConditionStepPrepare_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerConditionStepPrepare 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerConditionStepPrepare_SetValue());
	}

	public static IRoleTowerConditionStepPrepare Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepPrepare? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepPrepare
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerConditionStepPrepare CreateFromSetValue(IRoleTowerConditionStepPrepare_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepPrepare
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerConditionStepPrepare_SetValue ToSetValue()
	{
		return new IRoleTowerConditionStepPrepare_SetValue
		{
			Type = Type
		};
	}
}
