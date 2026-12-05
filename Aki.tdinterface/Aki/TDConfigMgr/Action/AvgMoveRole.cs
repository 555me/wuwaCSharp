using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AvgMoveRole : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AvgMoveRole? FbInstance;

	protected AvgMoveRole_SetValue? PocoInterface;

	private IEaseData _EaseCurveCache;

	private bool _EaseCurveInited;

	public virtual int RoleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RoleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RoleId;
		}
		set
		{
			GetOrCreatePoco().RoleId = value;
		}
	}

	public virtual EAvgRoleAnimationType AnimationType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnimationType;
			}
			if (PocoInterface == null)
			{
				return EAvgRoleAnimationType.Idle;
			}
			return PocoInterface.AnimationType;
		}
		set
		{
			GetOrCreatePoco().AnimationType = value;
		}
	}

	public virtual bool? IsAnimationLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAnimationLoop;
			}
			return PocoInterface?.IsAnimationLoop;
		}
		set
		{
			GetOrCreatePoco().IsAnimationLoop = value;
		}
	}

	public virtual EAvgRolePosition TargetPosition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetPosition;
			}
			if (PocoInterface == null)
			{
				return EAvgRolePosition.Center;
			}
			return PocoInterface.TargetPosition;
		}
		set
		{
			GetOrCreatePoco().TargetPosition = value;
		}
	}

	public virtual IEaseData EaseCurve
	{
		get
		{
			if (_EaseCurveInited)
			{
				return _EaseCurveCache;
			}
			_EaseCurveInited = true;
			if (FbInstance != null)
			{
				_EaseCurveCache = IEaseData.Create(FbInstance.EaseCurve);
			}
			else
			{
				_EaseCurveCache = PocoInterface?.EaseCurve;
			}
			return _EaseCurveCache;
		}
		set
		{
			GetOrCreatePoco().EaseCurve = value;
			_EaseCurveInited = false;
		}
	}

	private AvgMoveRole_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AvgMoveRole 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AvgMoveRole_SetValue());
	}

	public static AvgMoveRole Create(Aki.TDConfigMgr.Action.Fb.AvgMoveRole? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AvgMoveRole
		{
			FbInstance = instance
		};
	}

	public static AvgMoveRole CreateFromSetValue(AvgMoveRole_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AvgMoveRole
		{
			PocoInterface = value
		};
	}

	public AvgMoveRole_SetValue ToSetValue()
	{
		return new AvgMoveRole_SetValue
		{
			RoleId = RoleId,
			AnimationType = AnimationType,
			IsAnimationLoop = IsAnimationLoop,
			TargetPosition = TargetPosition,
			EaseCurve = EaseCurve
		};
	}
}
