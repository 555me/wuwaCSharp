using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrapDefenseConditionStepSpawnMonster : ITrapDefenseConditionStepBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepSpawnMonster? FbInstance;

	protected new ITrapDefenseConditionStepSpawnMonster_SetValue? PocoInterface;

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

	private ITrapDefenseConditionStepSpawnMonster_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefenseConditionStepSpawnMonster 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefenseConditionStepSpawnMonster_SetValue());
	}

	public static ITrapDefenseConditionStepSpawnMonster Create(Aki.TDConfigMgr.Quest.Fb.ITrapDefenseConditionStepSpawnMonster? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepSpawnMonster
		{
			FbInstance = instance
		};
	}

	public static ITrapDefenseConditionStepSpawnMonster CreateFromSetValue(ITrapDefenseConditionStepSpawnMonster_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefenseConditionStepSpawnMonster
		{
			PocoInterface = value
		};
	}

	public new ITrapDefenseConditionStepSpawnMonster_SetValue ToSetValue()
	{
		return new ITrapDefenseConditionStepSpawnMonster_SetValue
		{
			Type = Type
		};
	}
}
