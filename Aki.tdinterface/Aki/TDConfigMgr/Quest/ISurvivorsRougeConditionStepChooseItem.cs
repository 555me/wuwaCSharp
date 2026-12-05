using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurvivorsRougeConditionStepChooseItem : ISurvivorsRougeConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepChooseItem? FbInstance;

	protected new ISurvivorsRougeConditionStepChooseItem_SetValue? PocoInterface;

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

	private ISurvivorsRougeConditionStepChooseItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISurvivorsRougeConditionStepChooseItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISurvivorsRougeConditionStepChooseItem_SetValue());
	}

	public static ISurvivorsRougeConditionStepChooseItem Create(Aki.TDConfigMgr.Quest.Fb.ISurvivorsRougeConditionStepChooseItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepChooseItem
		{
			FbInstance = instance
		};
	}

	public static ISurvivorsRougeConditionStepChooseItem CreateFromSetValue(ISurvivorsRougeConditionStepChooseItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurvivorsRougeConditionStepChooseItem
		{
			PocoInterface = value
		};
	}

	public new ISurvivorsRougeConditionStepChooseItem_SetValue ToSetValue()
	{
		return new ISurvivorsRougeConditionStepChooseItem_SetValue
		{
			Type = Type
		};
	}
}
