using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SceneItemMovementComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SceneItemMovementComponent? FbInstance;

	protected new SceneItemMovementComponent_SetValue? PocoInterface;

	private ISplineMove _PatrolCache;

	private bool _PatrolInited;

	private IMovementPlatformConfig _PlatformConfigCache;

	private bool _PlatformConfigInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual ISplineMove? Patrol
	{
		get
		{
			if (_PatrolInited)
			{
				return _PatrolCache;
			}
			_PatrolInited = true;
			if (FbInstance != null)
			{
				_PatrolCache = ISplineMove.Create(FbInstance.Patrol);
			}
			else
			{
				_PatrolCache = PocoInterface?.Patrol;
			}
			return _PatrolCache;
		}
		set
		{
			GetOrCreatePoco().Patrol = value;
			_PatrolInited = false;
		}
	}

	public virtual IMovementPlatformConfig? PlatformConfig
	{
		get
		{
			if (_PlatformConfigInited)
			{
				return _PlatformConfigCache;
			}
			_PlatformConfigInited = true;
			if (FbInstance != null)
			{
				_PlatformConfigCache = IMovementPlatformConfig.Create(FbInstance.PlatformConfig);
			}
			else
			{
				_PlatformConfigCache = PocoInterface?.PlatformConfig;
			}
			return _PlatformConfigCache;
		}
		set
		{
			GetOrCreatePoco().PlatformConfig = value;
			_PlatformConfigInited = false;
		}
	}

	private SceneItemMovementComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SceneItemMovementComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SceneItemMovementComponent_SetValue());
	}

	public static SceneItemMovementComponent Create(Aki.TDConfigMgr.Component.Fb.SceneItemMovementComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SceneItemMovementComponent
		{
			FbInstance = instance
		};
	}

	public static SceneItemMovementComponent CreateFromSetValue(SceneItemMovementComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SceneItemMovementComponent
		{
			PocoInterface = value
		};
	}

	public new SceneItemMovementComponent_SetValue ToSetValue()
	{
		return new SceneItemMovementComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Patrol = Patrol,
			PlatformConfig = PlatformConfig
		};
	}
}
