using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IProjectileMotion : IThrowMotion
{
	protected new Aki.TDConfigMgr.Component.Fb.IProjectileMotion? FbInstance;

	protected new IProjectileMotion_SetValue? PocoInterface;

	private ISpeedCurveMotion _MatchSpeedCurveCache;

	private bool _MatchSpeedCurveInited;

	public override EThrowMotion Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EThrowMotion.Projectile;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Velocity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Velocity;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Velocity;
		}
		set
		{
			GetOrCreatePoco().Velocity = value;
		}
	}

	public virtual float AngularVelocity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AngularVelocity;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.AngularVelocity;
		}
		set
		{
			GetOrCreatePoco().AngularVelocity = value;
		}
	}

	public virtual string? CameraShake
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraShake;
			}
			return PocoInterface?.CameraShake;
		}
		set
		{
			GetOrCreatePoco().CameraShake = value;
		}
	}

	public virtual ISpeedCurveMotion? MatchSpeedCurve
	{
		get
		{
			if (_MatchSpeedCurveInited)
			{
				return _MatchSpeedCurveCache;
			}
			_MatchSpeedCurveInited = true;
			if (FbInstance != null)
			{
				_MatchSpeedCurveCache = ISpeedCurveMotion.Create(FbInstance.MatchSpeedCurve);
			}
			else
			{
				_MatchSpeedCurveCache = PocoInterface?.MatchSpeedCurve;
			}
			return _MatchSpeedCurveCache;
		}
		set
		{
			GetOrCreatePoco().MatchSpeedCurve = value;
			_MatchSpeedCurveInited = false;
		}
	}

	private IProjectileMotion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProjectileMotion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProjectileMotion_SetValue());
	}

	public static IProjectileMotion Create(Aki.TDConfigMgr.Component.Fb.IProjectileMotion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProjectileMotion
		{
			FbInstance = instance
		};
	}

	public static IProjectileMotion CreateFromSetValue(IProjectileMotion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProjectileMotion
		{
			PocoInterface = value
		};
	}

	public new IProjectileMotion_SetValue ToSetValue()
	{
		return new IProjectileMotion_SetValue
		{
			Type = Type,
			Velocity = Velocity,
			AngularVelocity = AngularVelocity,
			CameraShake = CameraShake,
			MatchSpeedCurve = MatchSpeedCurve
		};
	}
}
