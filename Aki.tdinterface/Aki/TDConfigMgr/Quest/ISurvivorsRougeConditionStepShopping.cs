using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeConditionStepShopping : ISurvivorsRougeConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepShopping? FbInstance;

	protected new ISurvivorsRougeConditionStepShopping_SetValue? PocoInterface;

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

	private ISurvivorsRougeConditionStepShopping_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeConditionStepShopping_SetValue());
	}

	public static ISurvivorsRougeConditionStepShopping Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepShopping? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepShopping
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeConditionStepShopping CreateFromSetValue(ISurvivorsRougeConditionStepShopping_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepShopping
		{
			PocoInterface = value
		};
	}

	public new ISurvivorsRougeConditionStepShopping_SetValue ToSetValue()
	{
		return new ISurvivorsRougeConditionStepShopping_SetValue
		{
			Type = Type
		};
	}
}
