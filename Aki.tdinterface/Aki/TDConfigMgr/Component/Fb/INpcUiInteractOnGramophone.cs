using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcUiInteractOnGramophone : INpcUiInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnGramophone Instance;

	private PlayFlow? _EnterFlowCache;

	private bool _EnterFlowInited;

	private PlayFlow? _FailedFlowCache;

	private bool _FailedFlowInited;

	private PlayFlow? _SuccessFlowCache;

	private bool _SuccessFlowInited;

	public override ENpcUiInteractType Type => (ENpcUiInteractType)Instance.Type;

	public virtual string EnterMontage => Instance.EnterMontage;

	public virtual string StandByMontage => Instance.StandByMontage;

	public virtual string SwitchMusicMontage => Instance.SwitchMusicMontage;

	public virtual string ExitMontage => Instance.ExitMontage;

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

	public virtual PlayFlow? FailedFlow
	{
		get
		{
			if (_FailedFlowInited)
			{
				return _FailedFlowCache;
			}
			_FailedFlowInited = true;
			_FailedFlowCache = PlayFlow.Create(Instance.FailedFlow);
			return _FailedFlowCache;
		}
	}

	public virtual PlayFlow? SuccessFlow
	{
		get
		{
			if (_SuccessFlowInited)
			{
				return _SuccessFlowCache;
			}
			_SuccessFlowInited = true;
			_SuccessFlowCache = PlayFlow.Create(Instance.SuccessFlow);
			return _SuccessFlowCache;
		}
	}

	public static INpcUiInteractOnGramophone Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnGramophone? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcUiInteractOnGramophone
		{
			Instance = instance.Value
		};
	}
}
