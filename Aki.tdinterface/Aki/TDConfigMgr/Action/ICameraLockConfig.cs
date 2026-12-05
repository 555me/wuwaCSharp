using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraLockConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraLockConfig? FbInstance;

	protected ICameraLockConfig_SetValue? PocoInterface;

	private ICameraLockTargetPosition _LockTargetCache;

	private bool _LockTargetInited;

	private ICameraLockParams _CameraParamsCache;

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
			if (FbInstance != null)
			{
				_LockTargetCache = ICameraLockTargetPosition.Create(FbInstance.LockTarget);
			}
			else
			{
				_LockTargetCache = PocoInterface?.LockTarget;
			}
			return _LockTargetCache;
		}
		set
		{
			GetOrCreatePoco().LockTarget = value;
			_LockTargetInited = false;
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
			if (FbInstance != null)
			{
				_CameraParamsCache = ICameraLockParams.Create(FbInstance.CameraParams);
			}
			else
			{
				_CameraParamsCache = PocoInterface?.CameraParams;
			}
			return _CameraParamsCache;
		}
		set
		{
			GetOrCreatePoco().CameraParams = value;
			_CameraParamsInited = false;
		}
	}

	private ICameraLockConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraLockConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraLockConfig_SetValue());
	}

	public static ICameraLockConfig Create(Aki.TDConfigMgr.Action.Fb.ICameraLockConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraLockConfig
		{
			FbInstance = instance
		};
	}

	public static ICameraLockConfig CreateFromSetValue(ICameraLockConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraLockConfig
		{
			PocoInterface = value
		};
	}

	public ICameraLockConfig_SetValue ToSetValue()
	{
		return new ICameraLockConfig_SetValue
		{
			LockTarget = LockTarget,
			CameraParams = CameraParams
		};
	}
}
