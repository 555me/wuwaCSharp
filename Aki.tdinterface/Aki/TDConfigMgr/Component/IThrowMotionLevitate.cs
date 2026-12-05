using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IThrowMotionLevitate : IThrowMotion
{
	protected new Aki.TDConfigMgr.Component.Fb.IThrowMotionLevitate? FbInstance;

	protected new IThrowMotionLevitate_SetValue? PocoInterface;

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

	public virtual float MoveTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MoveTime;
		}
		set
		{
			GetOrCreatePoco().MoveTime = value;
		}
	}

	public virtual float? RayRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RayRadius;
			}
			return PocoInterface?.RayRadius;
		}
		set
		{
			GetOrCreatePoco().RayRadius = value;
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

	private IThrowMotionLevitate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IThrowMotionLevitate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IThrowMotionLevitate_SetValue());
	}

	public static IThrowMotionLevitate Create(Aki.TDConfigMgr.Component.Fb.IThrowMotionLevitate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IThrowMotionLevitate
		{
			FbInstance = instance
		};
	}

	public static IThrowMotionLevitate CreateFromSetValue(IThrowMotionLevitate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IThrowMotionLevitate
		{
			PocoInterface = value
		};
	}

	public new IThrowMotionLevitate_SetValue ToSetValue()
	{
		return new IThrowMotionLevitate_SetValue
		{
			Type = Type,
			Velocity = Velocity,
			VelocityCurve = VelocityCurve,
			MoveTime = MoveTime,
			RayRadius = RayRadius,
			RenderTrajectoryConfig = RenderTrajectoryConfig
		};
	}
}
