using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeConditionStepBase
{
	protected Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepBase? FbInstance;

	protected ISurvivorsRougeConditionStepBase_SetValue? PocoInterface;

	public virtual ESurvivorsRougeConditionStep Type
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

	private ISurvivorsRougeConditionStepBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISurvivorsRougeConditionStepBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeConditionStepBase_SetValue());
	}

	public static ISurvivorsRougeConditionStepBase Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepBase
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeConditionStepBase CreateFromSetValue(ISurvivorsRougeConditionStepBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepBase
		{
			PocoInterface = value
		};
	}

	public ISurvivorsRougeConditionStepBase_SetValue ToSetValue()
	{
		return new ISurvivorsRougeConditionStepBase_SetValue
		{
			Type = Type
		};
	}
}
