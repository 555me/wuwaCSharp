using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKuroSimpleCombatKillMonsterSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IKuroSimpleCombatKillMonsterSystemConfig? FbInstance;

	protected new IKuroSimpleCombatKillMonsterSystemConfig_SetValue? PocoInterface;

	public override EEnableSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSystemType.GradingSystem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IKuroSimpleCombatKillMonsterSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKuroSimpleCombatKillMonsterSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKuroSimpleCombatKillMonsterSystemConfig_SetValue());
	}

	public static IKuroSimpleCombatKillMonsterSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IKuroSimpleCombatKillMonsterSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKuroSimpleCombatKillMonsterSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IKuroSimpleCombatKillMonsterSystemConfig CreateFromSetValue(IKuroSimpleCombatKillMonsterSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKuroSimpleCombatKillMonsterSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IKuroSimpleCombatKillMonsterSystemConfig_SetValue ToSetValue()
	{
		return new IKuroSimpleCombatKillMonsterSystemConfig_SetValue
		{
			Type = Type
		};
	}
}
