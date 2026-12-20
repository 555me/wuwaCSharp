using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeConditionStepChooseWeapon : ISurvivorsRougeConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepChooseWeapon? FbInstance;

	protected new ISurvivorsRougeConditionStepChooseWeapon_SetValue? PocoInterface;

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

	private ISurvivorsRougeConditionStepChooseWeapon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeConditionStepChooseWeapon_SetValue());
	}

	public static ISurvivorsRougeConditionStepChooseWeapon Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepChooseWeapon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepChooseWeapon
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeConditionStepChooseWeapon CreateFromSetValue(ISurvivorsRougeConditionStepChooseWeapon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepChooseWeapon
		{
			PocoInterface = value
		};
	}

	public new ISurvivorsRougeConditionStepChooseWeapon_SetValue ToSetValue()
	{
		return new ISurvivorsRougeConditionStepChooseWeapon_SetValue
		{
			Type = Type
		};
	}
}
