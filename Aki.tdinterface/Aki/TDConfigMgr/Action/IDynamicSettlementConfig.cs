using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDynamicSettlementConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IDynamicSettlementConfig? FbInstance;

	protected IDynamicSettlementConfig_SetValue? PocoInterface;

	public virtual EDynamicSettlementType Type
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

	private IDynamicSettlementConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicSettlementConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicSettlementConfig_SetValue());
	}

	public static IDynamicSettlementConfig Create(Aki.TDConfigMgr.Action.Fb.IDynamicSettlementConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicSettlementConfig
		{
			FbInstance = instance
		};
	}

	public static IDynamicSettlementConfig CreateFromSetValue(IDynamicSettlementConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicSettlementConfig
		{
			PocoInterface = value
		};
	}

	public IDynamicSettlementConfig_SetValue ToSetValue()
	{
		return new IDynamicSettlementConfig_SetValue
		{
			Type = Type
		};
	}
}
