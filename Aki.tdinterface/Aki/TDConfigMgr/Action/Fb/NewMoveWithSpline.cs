using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class NewMoveWithSpline : ActionParams
{
	private INewMoveWithSpline Instance;

	private Aki.TDConfigMgr.Action.INewSplineMoveTarget _MoveTargetCache;

	private bool _MoveTargetInited;

	private IFrontAxleTrackingSplineMove? _MoveCache;

	private bool _MoveInited;

	public virtual Aki.TDConfigMgr.Action.INewSplineMoveTarget MoveTarget
	{
		get
		{
			if (_MoveTargetInited)
			{
				return _MoveTargetCache;
			}
			_MoveTargetInited = true;
			_MoveTargetCache = ActionReadHelper.ReadNewMoveWithSpline_MoveTarget(Instance);
			return _MoveTargetCache;
		}
	}

	public virtual IFrontAxleTrackingSplineMove? Move
	{
		get
		{
			if (_MoveInited)
			{
				return _MoveCache;
			}
			_MoveInited = true;
			_MoveCache = IFrontAxleTrackingSplineMove.Create(Instance.Move);
			return _MoveCache;
		}
	}

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual int? StartPointIndex
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartPointIndex;
		}
	}

	public virtual int? EndPointIndex
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.EndPointIndex;
		}
	}

	public virtual bool? IsStartFromCurrentPos
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsStartFromCurrentPos;
		}
	}

	public virtual bool? IsFollowStrictly
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.IsFollowStrictly;
		}
	}

	public static NewMoveWithSpline Create(INewMoveWithSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new NewMoveWithSpline
		{
			Instance = instance.Value
		};
	}
}
