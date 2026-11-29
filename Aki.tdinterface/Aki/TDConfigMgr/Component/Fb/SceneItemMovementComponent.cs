using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SceneItemMovementComponent : IComponentBase
{
	private ISceneItemMovementComponent Instance;

	private ISplineMove? _PatrolCache;

	private bool _PatrolInited;

	private IMovementPlatformConfig? _PlatformConfigCache;

	private bool _PlatformConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual ISplineMove? Patrol
	{
		get
		{
			if (_PatrolInited)
			{
				return _PatrolCache;
			}
			_PatrolInited = true;
			_PatrolCache = ISplineMove.Create(Instance.Patrol);
			return _PatrolCache;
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
			_PlatformConfigCache = IMovementPlatformConfig.Create(Instance.PlatformConfig);
			return _PlatformConfigCache;
		}
	}

	public static SceneItemMovementComponent Create(ISceneItemMovementComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SceneItemMovementComponent
		{
			Instance = instance.Value
		};
	}
}
