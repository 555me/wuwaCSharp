using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeConditionStepEnd : ISurvivorsRougeConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepEnd? FbInstance;

	protected new ISurvivorsRougeConditionStepEnd_SetValue? PocoInterface;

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

	private ISurvivorsRougeConditionStepEnd_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISurvivorsRougeConditionStepEnd 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeConditionStepEnd_SetValue());
	}

	public static ISurvivorsRougeConditionStepEnd Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepEnd? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepEnd
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeConditionStepEnd CreateFromSetValue(ISurvivorsRougeConditionStepEnd_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepEnd
		{
			PocoInterface = value
		};
	}

	public new ISurvivorsRougeConditionStepEnd_SetValue ToSetValue()
	{
		return new ISurvivorsRougeConditionStepEnd_SetValue
		{
			Type = Type
		};
	}
}
