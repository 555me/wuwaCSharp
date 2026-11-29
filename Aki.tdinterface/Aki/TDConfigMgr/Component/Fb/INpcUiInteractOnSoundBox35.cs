using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcUiInteractOnSoundBox35 : INpcUiInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnSoundBox35 Instance;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _EnterFlowCache;

	private bool _EnterFlowInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _ShopSuccessFlowCache;

	private bool _ShopSuccessFlowInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _ShopFailedFlowCache;

	private bool _ShopFailedFlowInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _UpgradeFlowCache;

	private bool _UpgradeFlowInited;

	private Aki.TDConfigMgr.Action.IMontageConfig _ExitMontageCache;

	private bool _ExitMontageInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _ExitFlowCache;

	private bool _ExitFlowInited;

	public override ENpcUiInteractType Type => (ENpcUiInteractType)Instance.Type;

	public virtual string EnterMontage => Instance.EnterMontage;

	public virtual string StandByMontage => Instance.StandByMontage;

	public virtual string ShopSuccessMontage => Instance.ShopSuccessMontage;

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow EnterFlow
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

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow ShopSuccessFlow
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

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow ShopFailedFlow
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

	public virtual string? UpgradeSequence => Instance.UpgradeSequence;

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow? UpgradeFlow
	{
		get
		{
			if (_UpgradeFlowInited)
			{
				return _UpgradeFlowCache;
			}
			_UpgradeFlowInited = true;
			_UpgradeFlowCache = Aki.TDConfigMgr.Action.Fb.PlayFlow.Create(Instance.UpgradeFlow);
			return _UpgradeFlowCache;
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
			_ExitMontageCache = ComponentReadHelper.ReadINpcUiInteractOnSoundBox35_ExitMontage(Instance);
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

	public static INpcUiInteractOnSoundBox35 Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnSoundBox35? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcUiInteractOnSoundBox35
		{
			Instance = instance.Value
		};
	}
}
