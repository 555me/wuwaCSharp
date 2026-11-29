using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterCombatInteractionWaterBoxStagnation : IMonsterCombatInteractionConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMonsterCombatInteractionWaterBoxStagnation? FbInstance;

	protected new IMonsterCombatInteractionWaterBoxStagnation_SetValue? PocoInterface;

	public override EMonsterCombatInteractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterCombatInteractionType.WaterBoxStagnation;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMonsterCombatInteractionWaterBoxStagnation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterCombatInteractionWaterBoxStagnation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterCombatInteractionWaterBoxStagnation_SetValue());
	}

	public static IMonsterCombatInteractionWaterBoxStagnation Create(Aki.TDConfigMgr.Component.Fb.IMonsterCombatInteractionWaterBoxStagnation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterCombatInteractionWaterBoxStagnation
		{
			FbInstance = instance
		};
	}

	public static IMonsterCombatInteractionWaterBoxStagnation CreateFromSetValue(IMonsterCombatInteractionWaterBoxStagnation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterCombatInteractionWaterBoxStagnation
		{
			PocoInterface = value
		};
	}

	public new IMonsterCombatInteractionWaterBoxStagnation_SetValue ToSetValue()
	{
		return new IMonsterCombatInteractionWaterBoxStagnation_SetValue
		{
			Type = Type
		};
	}
}
