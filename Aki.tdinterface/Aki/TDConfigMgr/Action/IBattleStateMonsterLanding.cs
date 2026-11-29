using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBattleStateMonsterLanding : ISetBattleTagType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBattleStateMonsterLanding? FbInstance;

	protected new IBattleStateMonsterLanding_SetValue? PocoInterface;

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

	private IBattleStateMonsterLanding_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBattleStateMonsterLanding 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBattleStateMonsterLanding_SetValue());
	}

	public static IBattleStateMonsterLanding Create(Aki.TDConfigMgr.Action.Fb.IBattleStateMonsterLanding? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBattleStateMonsterLanding
		{
			FbInstance = instance
		};
	}

	public static IBattleStateMonsterLanding CreateFromSetValue(IBattleStateMonsterLanding_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBattleStateMonsterLanding
		{
			PocoInterface = value
		};
	}

	public new IBattleStateMonsterLanding_SetValue ToSetValue()
	{
		return new IBattleStateMonsterLanding_SetValue
		{
			Type = Type
		};
	}
}
