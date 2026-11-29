using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerConditionStepLoadSubLevel : IRoleTowerConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepLoadSubLevel? FbInstance;

	protected new IRoleTowerConditionStepLoadSubLevel_SetValue? PocoInterface;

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

	private IRoleTowerConditionStepLoadSubLevel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerConditionStepLoadSubLevel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerConditionStepLoadSubLevel_SetValue());
	}

	public static IRoleTowerConditionStepLoadSubLevel Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepLoadSubLevel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepLoadSubLevel
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerConditionStepLoadSubLevel CreateFromSetValue(IRoleTowerConditionStepLoadSubLevel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepLoadSubLevel
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerConditionStepLoadSubLevel_SetValue ToSetValue()
	{
		return new IRoleTowerConditionStepLoadSubLevel_SetValue
		{
			Type = Type
		};
	}
}
