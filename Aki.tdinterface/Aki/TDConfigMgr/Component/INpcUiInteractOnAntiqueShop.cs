using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnAntiqueShop : INpcUiInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnAntiqueShop? FbInstance;

	protected new INpcUiInteractOnAntiqueShop_SetValue? PocoInterface;

	private PlayFlow _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow _ShopSuccessFlowCache;

	private bool _ShopSuccessFlowInited;

	private PlayFlow _ShopFailedFlowCache;

	private bool _ShopFailedFlowInited;

	private PlayFlow _ExitFlowCache;

	private bool _ExitFlowInited;

	public override ENpcUiInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcUiInteractType.HandInItem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string EnterMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EnterMontage;
		}
		set
		{
			GetOrCreatePoco().EnterMontage = value;
		}
	}

	public virtual string StandByMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StandByMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.StandByMontage;
		}
		set
		{
			GetOrCreatePoco().StandByMontage = value;
		}
	}

	public virtual string ShopSuccessMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShopSuccessMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ShopSuccessMontage;
		}
		set
		{
			GetOrCreatePoco().ShopSuccessMontage = value;
		}
	}

	public virtual PlayFlow EnterFlow
	{
		get
		{
			if (_EnterFlowInited)
			{
				return _EnterFlowCache;
			}
			_EnterFlowInited = true;
			if (FbInstance != null)
			{
				_EnterFlowCache = PlayFlow.Create(FbInstance.EnterFlow);
			}
			else
			{
				_EnterFlowCache = PocoInterface?.EnterFlow;
			}
			return _EnterFlowCache;
		}
		set
		{
			GetOrCreatePoco().EnterFlow = value;
			_EnterFlowInited = false;
		}
	}

	public virtual PlayFlow ShopSuccessFlow
	{
		get
		{
			if (_ShopSuccessFlowInited)
			{
				return _ShopSuccessFlowCache;
			}
			_ShopSuccessFlowInited = true;
			if (FbInstance != null)
			{
				_ShopSuccessFlowCache = PlayFlow.Create(FbInstance.ShopSuccessFlow);
			}
			else
			{
				_ShopSuccessFlowCache = PocoInterface?.ShopSuccessFlow;
			}
			return _ShopSuccessFlowCache;
		}
		set
		{
			GetOrCreatePoco().ShopSuccessFlow = value;
			_ShopSuccessFlowInited = false;
		}
	}

	public virtual PlayFlow ShopFailedFlow
	{
		get
		{
			if (_ShopFailedFlowInited)
			{
				return _ShopFailedFlowCache;
			}
			_ShopFailedFlowInited = true;
			if (FbInstance != null)
			{
				_ShopFailedFlowCache = PlayFlow.Create(FbInstance.ShopFailedFlow);
			}
			else
			{
				_ShopFailedFlowCache = PocoInterface?.ShopFailedFlow;
			}
			return _ShopFailedFlowCache;
		}
		set
		{
			GetOrCreatePoco().ShopFailedFlow = value;
			_ShopFailedFlowInited = false;
		}
	}

	public virtual string UpgradeSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UpgradeSequence;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.UpgradeSequence;
		}
		set
		{
			GetOrCreatePoco().UpgradeSequence = value;
		}
	}

	public virtual IMontageConfig? ExitMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExitMontage;
			}
			return PocoInterface?.ExitMontage;
		}
		set
		{
			GetOrCreatePoco().ExitMontage = value;
		}
	}

	public virtual PlayFlow? ExitFlow
	{
		get
		{
			if (_ExitFlowInited)
			{
				return _ExitFlowCache;
			}
			_ExitFlowInited = true;
			if (FbInstance != null)
			{
				_ExitFlowCache = PlayFlow.Create(FbInstance.ExitFlow);
			}
			else
			{
				_ExitFlowCache = PocoInterface?.ExitFlow;
			}
			return _ExitFlowCache;
		}
		set
		{
			GetOrCreatePoco().ExitFlow = value;
			_ExitFlowInited = false;
		}
	}

	private INpcUiInteractOnAntiqueShop_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractOnAntiqueShop 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractOnAntiqueShop_SetValue());
	}

	public static INpcUiInteractOnAntiqueShop Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnAntiqueShop? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractOnAntiqueShop
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractOnAntiqueShop CreateFromSetValue(INpcUiInteractOnAntiqueShop_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractOnAntiqueShop
		{
			PocoInterface = value
		};
	}

	public new INpcUiInteractOnAntiqueShop_SetValue ToSetValue()
	{
		return new INpcUiInteractOnAntiqueShop_SetValue
		{
			Type = Type,
			EnterMontage = EnterMontage,
			StandByMontage = StandByMontage,
			ShopSuccessMontage = ShopSuccessMontage,
			EnterFlow = EnterFlow,
			ShopSuccessFlow = ShopSuccessFlow,
			ShopFailedFlow = ShopFailedFlow,
			UpgradeSequence = UpgradeSequence,
			ExitMontage = ExitMontage,
			ExitFlow = ExitFlow
		};
	}
}
