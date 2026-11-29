using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrapDefenseConditionStepLoadAndRestoreMap : ITrapDefenseConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepLoadAndRestoreMap? FbInstance;

	protected new ITrapDefenseConditionStepLoadAndRestoreMap_SetValue? PocoInterface;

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

	private ITrapDefenseConditionStepLoadAndRestoreMap_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefenseConditionStepLoadAndRestoreMap 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefenseConditionStepLoadAndRestoreMap_SetValue());
	}

	public static ITrapDefenseConditionStepLoadAndRestoreMap Create(Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepLoadAndRestoreMap? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepLoadAndRestoreMap
		{
			FbInstance = instance
		};
	}

	public static ITrapDefenseConditionStepLoadAndRestoreMap CreateFromSetValue(ITrapDefenseConditionStepLoadAndRestoreMap_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepLoadAndRestoreMap
		{
			PocoInterface = value
		};
	}

	public new ITrapDefenseConditionStepLoadAndRestoreMap_SetValue ToSetValue()
	{
		return new ITrapDefenseConditionStepLoadAndRestoreMap_SetValue
		{
			Type = Type
		};
	}
}
