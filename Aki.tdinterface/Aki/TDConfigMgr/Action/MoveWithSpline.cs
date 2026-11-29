using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class MoveWithSpline : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.MoveWithSpline? FbInstance;

	protected MoveWithSpline_SetValue? PocoInterface;

	private ICheckClimb _CheckClimbCache;

	private bool _CheckClimbInited;

	private IMoveOnWallConfig _MoveOnWallConfigCache;

	private bool _MoveOnWallConfigInited;

	private INpcFollowConfig _NpcFollowCache;

	private bool _NpcFollowInited;

	public virtual ISplineMoveTargetType MoveTarget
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

	public virtual ICheckClimb? CheckClimb
	{
		get
		{
			if (_CheckClimbInited)
			{
				return _CheckClimbCache;
			}
			_CheckClimbInited = true;
			if (FbInstance != null)
			{
				_CheckClimbCache = ICheckClimb.Create(FbInstance.CheckClimb);
			}
			else
			{
				_CheckClimbCache = PocoInterface?.CheckClimb;
			}
			return _CheckClimbCache;
		}
		set
		{
			GetOrCreatePoco().CheckClimb = value;
			_CheckClimbInited = false;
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
			if (FbInstance != null)
			{
				_MoveOnWallConfigCache = IMoveOnWallConfig.Create(FbInstance.MoveOnWallConfig);
			}
			else
			{
				_MoveOnWallConfigCache = PocoInterface?.MoveOnWallConfig;
			}
			return _MoveOnWallConfigCache;
		}
		set
		{
			GetOrCreatePoco().MoveOnWallConfig = value;
			_MoveOnWallConfigInited = false;
		}
	}

	public virtual EMoveSpeed? MoveState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveState;
			}
			return PocoInterface?.MoveState;
		}
		set
		{
			GetOrCreatePoco().MoveState = value;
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

	public virtual bool? IsForceToFirstPoint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsForceToFirstPoint;
			}
			return PocoInterface?.IsForceToFirstPoint;
		}
		set
		{
			GetOrCreatePoco().IsForceToFirstPoint = value;
		}
	}

	public virtual bool? IsLookDir
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLookDir;
			}
			return PocoInterface?.IsLookDir;
		}
		set
		{
			GetOrCreatePoco().IsLookDir = value;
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
			if (FbInstance != null)
			{
				_NpcFollowCache = INpcFollowConfig.Create(FbInstance.NpcFollow);
			}
			else
			{
				_NpcFollowCache = PocoInterface?.NpcFollow;
			}
			return _NpcFollowCache;
		}
		set
		{
			GetOrCreatePoco().NpcFollow = value;
			_NpcFollowInited = false;
		}
	}

	public virtual bool? NpcCollisionEnabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NpcCollisionEnabled;
			}
			return PocoInterface?.NpcCollisionEnabled;
		}
		set
		{
			GetOrCreatePoco().NpcCollisionEnabled = value;
		}
	}

	private MoveWithSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("MoveWithSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new MoveWithSpline_SetValue());
	}

	public static MoveWithSpline Create(Aki.TDConfigMgr.Action.Fb.MoveWithSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new MoveWithSpline
		{
			FbInstance = instance
		};
	}

	public static MoveWithSpline CreateFromSetValue(MoveWithSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new MoveWithSpline
		{
			PocoInterface = value
		};
	}

	public MoveWithSpline_SetValue ToSetValue()
	{
		return new MoveWithSpline_SetValue
		{
			MoveTarget = MoveTarget,
			SplineEntityId = SplineEntityId,
			CheckClimb = CheckClimb,
			MoveOnWallConfig = MoveOnWallConfig,
			MoveState = MoveState,
			StartPointIndex = StartPointIndex,
			EndPointIndex = EndPointIndex,
			IsFollowStrictly = IsFollowStrictly,
			IsForceToFirstPoint = IsForceToFirstPoint,
			IsLookDir = IsLookDir,
			NpcFollow = NpcFollow,
			NpcCollisionEnabled = NpcCollisionEnabled
		};
	}
}
