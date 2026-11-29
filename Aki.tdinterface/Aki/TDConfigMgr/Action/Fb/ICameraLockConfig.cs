using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraLockConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraLockConfig Instance;

	private ICameraLockTargetPosition? _LockTargetCache;

	private bool _LockTargetInited;

	private ICameraLockParams? _CameraParamsCache;

	private bool _CameraParamsInited;

	public virtual ICameraLockTargetPosition LockTarget
	{
		get
		{
			if (_LockTargetInited)
			{
				return _LockTargetCache;
			}
			_LockTargetInited = true;
			_LockTargetCache = ICameraLockTargetPosition.Create(Instance.LockTarget);
			return _LockTargetCache;
		}
	}

	public virtual ICameraLockParams CameraParams
	{
		get
		{
			if (_CameraParamsInited)
			{
				return _CameraParamsCache;
			}
			_CameraParamsInited = true;
			_CameraParamsCache = ICameraLockParams.Create(Instance.CameraParams);
			return _CameraParamsCache;
		}
	}

	public static ICameraLockConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraLockConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraLockConfig
		{
			Instance = instance.Value
		};
	}
}
