using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcUiInteractOnHandInItem : INpcUiInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnHandInItem Instance;

	private PlayFlow? _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow? _HandInFailedFlowCache;

	private bool _HandInFailedFlowInited;

	public override ENpcUiInteractType Type => (ENpcUiInteractType)Instance.Type;

	public virtual string EnterMontage => Instance.EnterMontage;

	public virtual string StandByMontage => Instance.StandByMontage;

	public virtual string HandInFailedMontage => Instance.HandInFailedMontage;

	public virtual PlayFlow? EnterFlow
	{
		get
		{
			if (_EnterFlowInited)
			{
				return _EnterFlowCache;
			}
			_EnterFlowInited = true;
			_EnterFlowCache = PlayFlow.Create(Instance.EnterFlow);
			return _EnterFlowCache;
		}
	}

	public virtual PlayFlow? HandInFailedFlow
	{
		get
		{
			if (_HandInFailedFlowInited)
			{
				return _HandInFailedFlowCache;
			}
			_HandInFailedFlowInited = true;
			_HandInFailedFlowCache = PlayFlow.Create(Instance.HandInFailedFlow);
			return _HandInFailedFlowCache;
		}
	}

	public static INpcUiInteractOnHandInItem Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnHandInItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcUiInteractOnHandInItem
		{
			Instance = instance.Value
		};
	}
}
