using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrapDefenseConditionStepMapChange : ITrapDefenseConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepMapChange? FbInstance;

	protected new ITrapDefenseConditionStepMapChange_SetValue? PocoInterface;

	public override ETrapDefenseConditionStep Type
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

	private ITrapDefenseConditionStepMapChange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefenseConditionStepMapChange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefenseConditionStepMapChange_SetValue());
	}

	public static ITrapDefenseConditionStepMapChange Create(Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepMapChange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepMapChange
		{
			FbInstance = instance
		};
	}

	public static ITrapDefenseConditionStepMapChange CreateFromSetValue(ITrapDefenseConditionStepMapChange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepMapChange
		{
			PocoInterface = value
		};
	}

	public new ITrapDefenseConditionStepMapChange_SetValue ToSetValue()
	{
		return new ITrapDefenseConditionStepMapChange_SetValue
		{
			Type = Type
		};
	}
}
