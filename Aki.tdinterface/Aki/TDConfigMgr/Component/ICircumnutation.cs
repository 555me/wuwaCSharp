using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircumnutation : IThrowMotion
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircumnutation? FbInstance;

	protected new ICircumnutation_SetValue? PocoInterface;

	private IRenderTrajectoryConfig _RenderTrajectoryConfigCache;

	private bool _RenderTrajectoryConfigInited;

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

	public virtual string? VelocityCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VelocityCurve;
			}
			return PocoInterface?.VelocityCurve;
		}
		set
		{
			GetOrCreatePoco().VelocityCurve = value;
		}
	}

	public virtual EDirection Direction
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Direction;
			}
			if (PocoInterface == null)
			{
				return EDirection.Right;
			}
			return PocoInterface.Direction;
		}
		set
		{
			GetOrCreatePoco().Direction = value;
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

	public virtual float RotationSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotationSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RotationSpeed;
		}
		set
		{
			GetOrCreatePoco().RotationSpeed = value;
		}
	}

	public virtual string? AngularVelocityCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AngularVelocityCurve;
			}
			return PocoInterface?.AngularVelocityCurve;
		}
		set
		{
			GetOrCreatePoco().AngularVelocityCurve = value;
		}
	}

	public virtual IRenderTrajectoryConfig? RenderTrajectoryConfig
	{
		get
		{
			if (_RenderTrajectoryConfigInited)
			{
				return _RenderTrajectoryConfigCache;
			}
			_RenderTrajectoryConfigInited = true;
			if (FbInstance != null)
			{
				_RenderTrajectoryConfigCache = IRenderTrajectoryConfig.Create(FbInstance.RenderTrajectoryConfig);
			}
			else
			{
				_RenderTrajectoryConfigCache = PocoInterface?.RenderTrajectoryConfig;
			}
			return _RenderTrajectoryConfigCache;
		}
		set
		{
			GetOrCreatePoco().RenderTrajectoryConfig = value;
			_RenderTrajectoryConfigInited = false;
		}
	}

	private ICircumnutation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircumnutation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircumnutation_SetValue());
	}

	public static ICircumnutation Create(Aki.TDConfigMgr.Component.Fb.ICircumnutation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircumnutation
		{
			FbInstance = instance
		};
	}

	public static ICircumnutation CreateFromSetValue(ICircumnutation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircumnutation
		{
			PocoInterface = value
		};
	}

	public new ICircumnutation_SetValue ToSetValue()
	{
		return new ICircumnutation_SetValue
		{
			Type = Type,
			Velocity = Velocity,
			VelocityCurve = VelocityCurve,
			Direction = Direction,
			AngularVelocity = AngularVelocity,
			RotationSpeed = RotationSpeed,
			AngularVelocityCurve = AngularVelocityCurve,
			RenderTrajectoryConfig = RenderTrajectoryConfig
		};
	}
}
