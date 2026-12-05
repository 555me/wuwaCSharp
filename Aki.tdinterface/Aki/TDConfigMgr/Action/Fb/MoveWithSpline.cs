using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class MoveWithSpline : ActionParams
{
	private IMoveWithSpline Instance;

	private Aki.TDConfigMgr.Action.ISplineMoveTargetType _MoveTargetCache;

	private bool _MoveTargetInited;

	private ICheckClimb? _CheckClimbCache;

	private bool _CheckClimbInited;

	private IMoveOnWallConfig? _MoveOnWallConfigCache;

	private bool _MoveOnWallConfigInited;

	private INpcFollowConfig? _NpcFollowCache;

	private bool _NpcFollowInited;

	public virtual Aki.TDConfigMgr.Action.ISplineMoveTargetType MoveTarget
	{
		get
		{
			if (_MoveTargetInited)
			{
				return _MoveTargetCache;
			}
			_MoveTargetInited = true;
			_MoveTargetCache = ActionReadHelper.ReadMoveWithSpline_MoveTarget(Instance);
			return _MoveTargetCache;
		}
	}

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual ICheckClimb? CheckClimb
	{
		get
		{
			if (_CheckClimbInited)
			{
				return _CheckClimbCache;
			}
			_CheckClimbInited = true;
			_CheckClimbCache = ICheckClimb.Create(Instance.CheckClimb);
			return _CheckClimbCache;
		}
	}

	public virtual IMoveOnWallConfig? MoveOnWallConfig
	{
		get
		{
			if (_MoveOnWallConfigInited)
			{
				return _MoveOnWallConfigCache;
			}
			_MoveOnWallConfigInited = true;
			_MoveOnWallConfigCache = IMoveOnWallConfig.Create(Instance.MoveOnWallConfig);
			return _MoveOnWallConfigCache;
		}
	}

	public virtual EMoveSpeed? MoveState
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EMoveSpeed)Instance.MoveState;
		}
	}

	public virtual int? StartPointIndex
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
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
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.EndPointIndex;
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

	public virtual bool? IsForceToFirstPoint
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.IsForceToFirstPoint;
		}
	}

	public virtual bool? IsLookDir
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.IsLookDir;
		}
	}

	public virtual INpcFollowConfig? NpcFollow
	{
		get
		{
			if (_NpcFollowInited)
			{
				return _NpcFollowCache;
			}
			_NpcFollowInited = true;
			_NpcFollowCache = INpcFollowConfig.Create(Instance.NpcFollow);
			return _NpcFollowCache;
		}
	}

	public virtual bool? NpcCollisionEnabled
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.NpcCollisionEnabled;
		}
	}

	public static MoveWithSpline Create(IMoveWithSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new MoveWithSpline
		{
			Instance = instance.Value
		};
	}
}
