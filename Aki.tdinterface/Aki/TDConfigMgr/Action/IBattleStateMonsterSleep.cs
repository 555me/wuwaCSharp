using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBattleStateMonsterSleep : ISetBattleTagType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBattleStateMonsterSleep? FbInstance;

	protected new IBattleStateMonsterSleep_SetValue? PocoInterface;

	public override ESetBattleTagType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetBattleTagType.BattleMonsterLanding;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBattleStateMonsterSleep_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBattleStateMonsterSleep 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBattleStateMonsterSleep_SetValue());
	}

	public static IBattleStateMonsterSleep Create(Aki.TDConfigMgr.Action.Fb.IBattleStateMonsterSleep? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBattleStateMonsterSleep
		{
			FbInstance = instance
		};
	}

	public static IBattleStateMonsterSleep CreateFromSetValue(IBattleStateMonsterSleep_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBattleStateMonsterSleep
		{
			PocoInterface = value
		};
	}

	public new IBattleStateMonsterSleep_SetValue ToSetValue()
	{
		return new IBattleStateMonsterSleep_SetValue
		{
			Type = Type
		};
	}
}
