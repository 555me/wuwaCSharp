using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBattleSettlement : IDynamicSettlementConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IBattleSettlement? FbInstance;

	protected new IBattleSettlement_SetValue? PocoInterface;

	public override EDynamicSettlementType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDynamicSettlementType.Battle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? GamePlayCue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GamePlayCue;
			}
			return PocoInterface?.GamePlayCue;
		}
		set
		{
			GetOrCreatePoco().GamePlayCue = value;
		}
	}

	public virtual EBattleSettlementBgmType? BgmType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BgmType;
			}
			return PocoInterface?.BgmType;
		}
		set
		{
			GetOrCreatePoco().BgmType = value;
		}
	}

	private IBattleSettlement_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBattleSettlement 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBattleSettlement_SetValue());
	}

	public static IBattleSettlement Create(Aki.TDConfigMgr.Action.Fb.IBattleSettlement? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBattleSettlement
		{
			FbInstance = instance
		};
	}

	public static IBattleSettlement CreateFromSetValue(IBattleSettlement_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBattleSettlement
		{
			PocoInterface = value
		};
	}

	public new IBattleSettlement_SetValue ToSetValue()
	{
		return new IBattleSettlement_SetValue
		{
			Type = Type,
			GamePlayCue = GamePlayCue,
			BgmType = BgmType
		};
	}
}
