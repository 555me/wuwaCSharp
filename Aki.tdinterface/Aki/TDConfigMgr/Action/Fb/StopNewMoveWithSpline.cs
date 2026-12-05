using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class StopNewMoveWithSpline : ActionParams
{
	private IStopNewMoveWithSpline Instance;

	private Aki.TDConfigMgr.Action.INewSplineStopTarget _StopTargetCache;

	private bool _StopTargetInited;

	private Aki.TDConfigMgr.Action.IStopNewMoveWithSplineType _StopTypeCache;

	private bool _StopTypeInited;

	public virtual Aki.TDConfigMgr.Action.INewSplineStopTarget StopTarget
	{
		get
		{
			if (_StopTargetInited)
			{
				return _StopTargetCache;
			}
			_StopTargetInited = true;
			_StopTargetCache = ActionReadHelper.ReadStopNewMoveWithSpline_StopTarget(Instance);
			return _StopTargetCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IStopNewMoveWithSplineType StopType
	{
		get
		{
			if (_StopTypeInited)
			{
				return _StopTypeCache;
			}
			_StopTypeInited = true;
			_StopTypeCache = ActionReadHelper.ReadStopNewMoveWithSpline_StopType(Instance);
			return _StopTypeCache;
		}
	}

	public static StopNewMoveWithSpline Create(IStopNewMoveWithSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new StopNewMoveWithSpline
		{
			Instance = instance.Value
		};
	}
}
