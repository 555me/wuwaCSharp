using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcUiInteractOnShopNew : INpcUiInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnShopNew Instance;

	private Aki.TDConfigMgr.Action.IMontageConfig _EnterMontageCache;

	private bool _EnterMontageInited;

	private Aki.TDConfigMgr.Action.IMontageConfig _StandByMontageCache;

	private bool _StandByMontageInited;

	private Aki.TDConfigMgr.Action.IMontageConfig _ShopSuccessMontageCache;

	private bool _ShopSuccessMontageInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _EnterFlowCache;

	private bool _EnterFlowInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _ShopSuccessFlowCache;

	private bool _ShopSuccessFlowInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _ShopFailedFlowCache;

	private bool _ShopFailedFlowInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _WorkingFlowCache;

	private bool _WorkingFlowInited;

	private Aki.TDConfigMgr.Action.IMontageConfig _ExitMontageCache;

	private bool _ExitMontageInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _ExitFlowCache;

	private bool _ExitFlowInited;

	public override ENpcUiInteractType Type => (ENpcUiInteractType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.IMontageConfig EnterMontage
	{
		get
		{
			if (_EnterMontageInited)
			{
				return _EnterMontageCache;
			}
			_EnterMontageInited = true;
			_EnterMontageCache = ComponentReadHelper.ReadINpcUiInteractOnShopNew_EnterMontage(Instance);
			return _EnterMontageCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IMontageConfig StandByMontage
	{
		get
		{
			if (_StandByMontageInited)
			{
				return _StandByMontageCache;
			}
			_StandByMontageInited = true;
			_StandByMontageCache = ComponentReadHelper.ReadINpcUiInteractOnShopNew_StandByMontage(Instance);
			return _StandByMontageCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IMontageConfig ShopSuccessMontage
	{
		get
		{
			if (_ShopSuccessMontageInited)
			{
				return _ShopSuccessMontageCache;
			}
			_ShopSuccessMontageInited = true;
			_ShopSuccessMontageCache = ComponentReadHelper.ReadINpcUiInteractOnShopNew_ShopSuccessMontage(Instance);
			return _ShopSuccessMontageCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow? EnterFlow
	{
		get
		{
			if (_EnterFlowInited)
			{
				return _EnterFlowCache;
			}
			_EnterFlowInited = true;
			_EnterFlowCache = Aki.TDConfigMgr.Action.Fb.PlayFlow.Create(Instance.EnterFlow);
			return _EnterFlowCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow? ShopSuccessFlow
	{
		get
		{
			if (_ShopSuccessFlowInited)
			{
				return _ShopSuccessFlowCache;
			}
			_ShopSuccessFlowInited = true;
			_ShopSuccessFlowCache = Aki.TDConfigMgr.Action.Fb.PlayFlow.Create(Instance.ShopSuccessFlow);
			return _ShopSuccessFlowCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow? ShopFailedFlow
	{
		get
		{
			if (_ShopFailedFlowInited)
			{
				return _ShopFailedFlowCache;
			}
			_ShopFailedFlowInited = true;
			_ShopFailedFlowCache = Aki.TDConfigMgr.Action.Fb.PlayFlow.Create(Instance.ShopFailedFlow);
			return _ShopFailedFlowCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow? WorkingFlow
	{
		get
		{
			if (_WorkingFlowInited)
			{
				return _WorkingFlowCache;
			}
			_WorkingFlowInited = true;
			_WorkingFlowCache = Aki.TDConfigMgr.Action.Fb.PlayFlow.Create(Instance.WorkingFlow);
			return _WorkingFlowCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IMontageConfig ExitMontage
	{
		get
		{
			if (_ExitMontageInited)
			{
				return _ExitMontageCache;
			}
			_ExitMontageInited = true;
			_ExitMontageCache = ComponentReadHelper.ReadINpcUiInteractOnShopNew_ExitMontage(Instance);
			return _ExitMontageCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow? ExitFlow
	{
		get
		{
			if (_ExitFlowInited)
			{
				return _ExitFlowCache;
			}
			_ExitFlowInited = true;
			_ExitFlowCache = Aki.TDConfigMgr.Action.Fb.PlayFlow.Create(Instance.ExitFlow);
			return _ExitFlowCache;
		}
	}

	public static INpcUiInteractOnShopNew Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnShopNew? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcUiInteractOnShopNew
		{
			Instance = instance.Value
		};
	}
}
