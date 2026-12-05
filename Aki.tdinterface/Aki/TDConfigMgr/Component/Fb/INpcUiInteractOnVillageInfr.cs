using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcUiInteractOnVillageInfr : INpcUiInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnVillageInfr Instance;

	private Aki.TDConfigMgr.Action.IMontageConfig _EnterMontageCache;

	private bool _EnterMontageInited;

	private Aki.TDConfigMgr.Action.IMontageConfig _DeliverSuccessMontageCache;

	private bool _DeliverSuccessMontageInited;

	private Aki.TDConfigMgr.Action.IMontageConfig _CompleteMontageCache;

	private bool _CompleteMontageInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _EnterFlowCache;

	private bool _EnterFlowInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _DeliverSuccessFlowCache;

	private bool _DeliverSuccessFlowInited;

	private Aki.TDConfigMgr.Action.Fb.PlayFlow? _CompleteFlowCache;

	private bool _CompleteFlowInited;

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
			_EnterMontageCache = ComponentReadHelper.ReadINpcUiInteractOnVillageInfr_EnterMontage(Instance);
			return _EnterMontageCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IMontageConfig DeliverSuccessMontage
	{
		get
		{
			if (_DeliverSuccessMontageInited)
			{
				return _DeliverSuccessMontageCache;
			}
			_DeliverSuccessMontageInited = true;
			_DeliverSuccessMontageCache = ComponentReadHelper.ReadINpcUiInteractOnVillageInfr_DeliverSuccessMontage(Instance);
			return _DeliverSuccessMontageCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IMontageConfig CompleteMontage
	{
		get
		{
			if (_CompleteMontageInited)
			{
				return _CompleteMontageCache;
			}
			_CompleteMontageInited = true;
			_CompleteMontageCache = ComponentReadHelper.ReadINpcUiInteractOnVillageInfr_CompleteMontage(Instance);
			return _CompleteMontageCache;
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

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow? DeliverSuccessFlow
	{
		get
		{
			if (_DeliverSuccessFlowInited)
			{
				return _DeliverSuccessFlowCache;
			}
			_DeliverSuccessFlowInited = true;
			_DeliverSuccessFlowCache = Aki.TDConfigMgr.Action.Fb.PlayFlow.Create(Instance.DeliverSuccessFlow);
			return _DeliverSuccessFlowCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.Fb.PlayFlow? CompleteFlow
	{
		get
		{
			if (_CompleteFlowInited)
			{
				return _CompleteFlowCache;
			}
			_CompleteFlowInited = true;
			_CompleteFlowCache = Aki.TDConfigMgr.Action.Fb.PlayFlow.Create(Instance.CompleteFlow);
			return _CompleteFlowCache;
		}
	}

	public static INpcUiInteractOnVillageInfr Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnVillageInfr? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcUiInteractOnVillageInfr
		{
			Instance = instance.Value
		};
	}
}
