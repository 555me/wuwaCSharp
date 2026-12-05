using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayDynamicSettlement : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayDynamicSettlement? FbInstance;

	protected PlayDynamicSettlement_SetValue? PocoInterface;

	public virtual IDynamicSettlementConfig DynamicSettlementConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DynamicSettlementConfig;
			}
			return PocoInterface?.DynamicSettlementConfig;
		}
		set
		{
			GetOrCreatePoco().DynamicSettlementConfig = value;
		}
	}

	private PlayDynamicSettlement_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayDynamicSettlement 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayDynamicSettlement_SetValue());
	}

	public static PlayDynamicSettlement Create(Aki.TDConfigMgr.Action.Fb.PlayDynamicSettlement? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayDynamicSettlement
		{
			FbInstance = instance
		};
	}

	public static PlayDynamicSettlement CreateFromSetValue(PlayDynamicSettlement_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayDynamicSettlement
		{
			PocoInterface = value
		};
	}

	public PlayDynamicSettlement_SetValue ToSetValue()
	{
		return new PlayDynamicSettlement_SetValue
		{
			DynamicSettlementConfig = DynamicSettlementConfig
		};
	}
}
