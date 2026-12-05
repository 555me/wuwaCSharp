using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrapDefenseConditionStepBase
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepBase? FbInstance;

	protected ITrapDefenseConditionStepBase_SetValue? PocoInterface;

	public virtual ETrapDefenseConditionStep Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrapDefenseConditionStep.Reward;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITrapDefenseConditionStepBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefenseConditionStepBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefenseConditionStepBase_SetValue());
	}

	public static ITrapDefenseConditionStepBase Create(Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepBase
		{
			FbInstance = instance
		};
	}

	public static ITrapDefenseConditionStepBase CreateFromSetValue(ITrapDefenseConditionStepBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepBase
		{
			PocoInterface = value
		};
	}

	public ITrapDefenseConditionStepBase_SetValue ToSetValue()
	{
		return new ITrapDefenseConditionStepBase_SetValue
		{
			Type = Type
		};
	}
}
