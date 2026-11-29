using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterCombatInteractionConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMonsterCombatInteractionConfig? FbInstance;

	protected IMonsterCombatInteractionConfig_SetValue? PocoInterface;

	public virtual EMonsterCombatInteractionType Type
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

	private IMonsterCombatInteractionConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterCombatInteractionConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterCombatInteractionConfig_SetValue());
	}

	public static IMonsterCombatInteractionConfig Create(Aki.TDConfigMgr.Component.Fb.IMonsterCombatInteractionConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterCombatInteractionConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterCombatInteractionConfig CreateFromSetValue(IMonsterCombatInteractionConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterCombatInteractionConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterCombatInteractionConfig_SetValue ToSetValue()
	{
		return new IMonsterCombatInteractionConfig_SetValue
		{
			Type = Type
		};
	}
}
