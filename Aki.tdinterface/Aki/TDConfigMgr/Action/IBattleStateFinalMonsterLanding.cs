using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBattleStateFinalMonsterLanding : ISetBattleTagType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBattleStateFinalMonsterLanding? FbInstance;

	protected new IBattleStateFinalMonsterLanding_SetValue? PocoInterface;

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

	private IBattleStateFinalMonsterLanding_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBattleStateFinalMonsterLanding 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBattleStateFinalMonsterLanding_SetValue());
	}

	public static IBattleStateFinalMonsterLanding Create(Aki.TDConfigMgr.Action.Fb.IBattleStateFinalMonsterLanding? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBattleStateFinalMonsterLanding
		{
			FbInstance = instance
		};
	}

	public static IBattleStateFinalMonsterLanding CreateFromSetValue(IBattleStateFinalMonsterLanding_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBattleStateFinalMonsterLanding
		{
			PocoInterface = value
		};
	}

	public new IBattleStateFinalMonsterLanding_SetValue ToSetValue()
	{
		return new IBattleStateFinalMonsterLanding_SetValue
		{
			Type = Type
		};
	}
}
