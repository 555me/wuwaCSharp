using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDetectBattleMonsterOnGround : IDetectBattleTagType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDetectBattleMonsterOnGround? FbInstance;

	protected new IDetectBattleMonsterOnGround_SetValue? PocoInterface;

	public override EDetectBattleTagType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDetectBattleTagType.MonsterOnTheGround;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDetectBattleMonsterOnGround_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IDetectBattleMonsterOnGround_SetValue());
	}

	public static IDetectBattleMonsterOnGround Create(Aki.TDConfigMgr.Action.Fb.IDetectBattleMonsterOnGround? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDetectBattleMonsterOnGround
		{
			FbInstance = instance
		};
	}

	public static IDetectBattleMonsterOnGround CreateFromSetValue(IDetectBattleMonsterOnGround_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDetectBattleMonsterOnGround
		{
			PocoInterface = value
		};
	}

	public new IDetectBattleMonsterOnGround_SetValue ToSetValue()
	{
		return new IDetectBattleMonsterOnGround_SetValue
		{
			Type = Type
		};
	}
}
