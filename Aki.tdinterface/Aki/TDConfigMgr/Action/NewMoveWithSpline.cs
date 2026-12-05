using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class NewMoveWithSpline : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.NewMoveWithSpline? FbInstance;

	protected NewMoveWithSpline_SetValue? PocoInterface;

	private IFrontAxleTrackingSplineMove _MoveCache;

	private bool _MoveInited;

	public virtual INewSplineMoveTarget MoveTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveTarget;
			}
			return PocoInterface?.MoveTarget;
		}
		set
		{
			GetOrCreatePoco().MoveTarget = value;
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
			if (FbInstance != null)
			{
				_MoveCache = IFrontAxleTrackingSplineMove.Create(FbInstance.Move);
			}
			else
			{
				_MoveCache = PocoInterface?.Move;
			}
			return _MoveCache;
		}
		set
		{
			GetOrCreatePoco().Move = value;
			_MoveInited = false;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual int? StartPointIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartPointIndex;
			}
			return PocoInterface?.StartPointIndex;
		}
		set
		{
			GetOrCreatePoco().StartPointIndex = value;
		}
	}

	public virtual int? EndPointIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndPointIndex;
			}
			return PocoInterface?.EndPointIndex;
		}
		set
		{
			GetOrCreatePoco().EndPointIndex = value;
		}
	}

	public virtual bool? IsStartFromCurrentPos
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsStartFromCurrentPos;
			}
			return PocoInterface?.IsStartFromCurrentPos;
		}
		set
		{
			GetOrCreatePoco().IsStartFromCurrentPos = value;
		}
	}

	public virtual bool? IsFollowStrictly
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFollowStrictly;
			}
			return PocoInterface?.IsFollowStrictly;
		}
		set
		{
			GetOrCreatePoco().IsFollowStrictly = value;
		}
	}

	private NewMoveWithSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("NewMoveWithSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new NewMoveWithSpline_SetValue());
	}

	public static NewMoveWithSpline Create(Aki.TDConfigMgr.Action.Fb.NewMoveWithSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new NewMoveWithSpline
		{
			FbInstance = instance
		};
	}

	public static NewMoveWithSpline CreateFromSetValue(NewMoveWithSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new NewMoveWithSpline
		{
			PocoInterface = value
		};
	}

	public NewMoveWithSpline_SetValue ToSetValue()
	{
		return new NewMoveWithSpline_SetValue
		{
			MoveTarget = MoveTarget,
			Move = Move,
			SplineEntityId = SplineEntityId,
			StartPointIndex = StartPointIndex,
			EndPointIndex = EndPointIndex,
			IsStartFromCurrentPos = IsStartFromCurrentPos,
			IsFollowStrictly = IsFollowStrictly
		};
	}
}
