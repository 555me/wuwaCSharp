using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnShopNew : INpcUiInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnShopNew? FbInstance;

	protected new INpcUiInteractOnShopNew_SetValue? PocoInterface;

	private PlayFlow _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow _ShopSuccessFlowCache;

	private bool _ShopSuccessFlowInited;

	private PlayFlow _ShopFailedFlowCache;

	private bool _ShopFailedFlowInited;

	private PlayFlow _WorkingFlowCache;

	private bool _WorkingFlowInited;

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

	public virtual IMontageConfig? EnterMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterMontage;
			}
			return PocoInterface?.EnterMontage;
		}
		set
		{
			GetOrCreatePoco().EnterMontage = value;
		}
	}

	public virtual IMontageConfig? StandByMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StandByMontage;
			}
			return PocoInterface?.StandByMontage;
		}
		set
		{
			GetOrCreatePoco().StandByMontage = value;
		}
	}

	public virtual IMontageConfig? ShopSuccessMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShopSuccessMontage;
			}
			return PocoInterface?.ShopSuccessMontage;
		}
		set
		{
			GetOrCreatePoco().ShopSuccessMontage = value;
		}
	}

	public virtual PlayFlow? EnterFlow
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

	public virtual PlayFlow? ShopSuccessFlow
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

	public virtual PlayFlow? ShopFailedFlow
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

	public virtual PlayFlow? WorkingFlow
	{
		get
		{
			if (_WorkingFlowInited)
			{
				return _WorkingFlowCache;
			}
			_WorkingFlowInited = true;
			if (FbInstance != null)
			{
				_WorkingFlowCache = PlayFlow.Create(FbInstance.WorkingFlow);
			}
			else
			{
				_WorkingFlowCache = PocoInterface?.WorkingFlow;
			}
			return _WorkingFlowCache;
		}
		set
		{
			GetOrCreatePoco().WorkingFlow = value;
			_WorkingFlowInited = false;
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

	private INpcUiInteractOnShopNew_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractOnShopNew 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractOnShopNew_SetValue());
	}

	public static INpcUiInteractOnShopNew Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnShopNew? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractOnShopNew
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractOnShopNew CreateFromSetValue(INpcUiInteractOnShopNew_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractOnShopNew
		{
			PocoInterface = value
		};
	}

	public new INpcUiInteractOnShopNew_SetValue ToSetValue()
	{
		return new INpcUiInteractOnShopNew_SetValue
		{
			Type = Type,
			EnterMontage = EnterMontage,
			StandByMontage = StandByMontage,
			ShopSuccessMontage = ShopSuccessMontage,
			EnterFlow = EnterFlow,
			ShopSuccessFlow = ShopSuccessFlow,
			ShopFailedFlow = ShopFailedFlow,
			WorkingFlow = WorkingFlow,
			ExitMontage = ExitMontage,
			ExitFlow = ExitFlow
		};
	}
}
