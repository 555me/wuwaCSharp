using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveUiFinishConfig : ILiveUiConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveUiFinishConfig? FbInstance;

	protected new ILiveUiFinishConfig_SetValue? PocoInterface;

	public override ELiveUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveUiType.Start;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SettlementId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SettlementId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SettlementId;
		}
		set
		{
			GetOrCreatePoco().SettlementId = value;
		}
	}

	private ILiveUiFinishConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveUiFinishConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveUiFinishConfig_SetValue());
	}

	public static ILiveUiFinishConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveUiFinishConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveUiFinishConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveUiFinishConfig CreateFromSetValue(ILiveUiFinishConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveUiFinishConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveUiFinishConfig_SetValue ToSetValue()
	{
		return new ILiveUiFinishConfig_SetValue
		{
			Type = Type,
			SettlementId = SettlementId
		};
	}
}
