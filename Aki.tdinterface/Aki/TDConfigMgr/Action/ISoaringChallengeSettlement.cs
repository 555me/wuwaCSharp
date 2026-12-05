using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISoaringChallengeSettlement : IDynamicSettlementConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISoaringChallengeSettlement? FbInstance;

	protected new ISoaringChallengeSettlement_SetValue? PocoInterface;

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

	private ISoaringChallengeSettlement_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISoaringChallengeSettlement 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISoaringChallengeSettlement_SetValue());
	}

	public static ISoaringChallengeSettlement Create(Aki.TDConfigMgr.Action.Fb.ISoaringChallengeSettlement? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISoaringChallengeSettlement
		{
			FbInstance = instance
		};
	}

	public static ISoaringChallengeSettlement CreateFromSetValue(ISoaringChallengeSettlement_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISoaringChallengeSettlement
		{
			PocoInterface = value
		};
	}

	public new ISoaringChallengeSettlement_SetValue ToSetValue()
	{
		return new ISoaringChallengeSettlement_SetValue
		{
			Type = Type
		};
	}
}
