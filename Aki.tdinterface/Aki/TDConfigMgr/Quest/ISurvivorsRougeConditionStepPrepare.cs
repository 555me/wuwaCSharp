using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeConditionStepPrepare : ISurvivorsRougeConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepPrepare? FbInstance;

	protected new ISurvivorsRougeConditionStepPrepare_SetValue? PocoInterface;

	public override ESurvivorsRougeConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESurvivorsRougeConditionStep.Prepare;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISurvivorsRougeConditionStepPrepare_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISurvivorsRougeConditionStepPrepare 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeConditionStepPrepare_SetValue());
	}

	public static ISurvivorsRougeConditionStepPrepare Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepPrepare? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepPrepare
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeConditionStepPrepare CreateFromSetValue(ISurvivorsRougeConditionStepPrepare_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepPrepare
		{
			PocoInterface = value
		};
	}

	public new ISurvivorsRougeConditionStepPrepare_SetValue ToSetValue()
	{
		return new ISurvivorsRougeConditionStepPrepare_SetValue
		{
			Type = Type
		};
	}
}
