using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerConditionStepTeamUpgrade : IRoleTowerConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepTeamUpgrade? FbInstance;

	protected new IRoleTowerConditionStepTeamUpgrade_SetValue? PocoInterface;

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

	private IRoleTowerConditionStepTeamUpgrade_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerConditionStepTeamUpgrade 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerConditionStepTeamUpgrade_SetValue());
	}

	public static IRoleTowerConditionStepTeamUpgrade Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerConditionStepTeamUpgrade? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepTeamUpgrade
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerConditionStepTeamUpgrade CreateFromSetValue(IRoleTowerConditionStepTeamUpgrade_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerConditionStepTeamUpgrade
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerConditionStepTeamUpgrade_SetValue ToSetValue()
	{
		return new IRoleTowerConditionStepTeamUpgrade_SetValue
		{
			Type = Type
		};
	}
}
