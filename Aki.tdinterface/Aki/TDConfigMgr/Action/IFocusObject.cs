using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFocusObject
{
	protected Aki.TDConfigMgr.Action.Fb.IFocusObject? FbInstance;

	protected IFocusObject_SetValue? PocoInterface;

	private IFocusObjectRotationConfig _RotationConfigCache;

	private bool _RotationConfigInited;

	private IFocusObjectCameraConfig _CameraConfigCache;

	private bool _CameraConfigInited;

	public virtual IFocusObjectRotationConfig RotationConfig
	{
		get
		{
			if (_RotationConfigInited)
			{
				return _RotationConfigCache;
			}
			_RotationConfigInited = true;
			if (FbInstance != null)
			{
				_RotationConfigCache = IFocusObjectRotationConfig.Create(FbInstance.RotationConfig);
			}
			else
			{
				_RotationConfigCache = PocoInterface?.RotationConfig;
			}
			return _RotationConfigCache;
		}
		set
		{
			GetOrCreatePoco().RotationConfig = value;
			_RotationConfigInited = false;
		}
	}

	public virtual IFocusObjectCameraConfig CameraConfig
	{
		get
		{
			if (_CameraConfigInited)
			{
				return _CameraConfigCache;
			}
			_CameraConfigInited = true;
			if (FbInstance != null)
			{
				_CameraConfigCache = IFocusObjectCameraConfig.Create(FbInstance.CameraConfig);
			}
			else
			{
				_CameraConfigCache = PocoInterface?.CameraConfig;
			}
			return _CameraConfigCache;
		}
		set
		{
			GetOrCreatePoco().CameraConfig = value;
			_CameraConfigInited = false;
		}
	}

	public virtual int? LeaveIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeaveIndex;
			}
			return PocoInterface?.LeaveIndex;
		}
		set
		{
			GetOrCreatePoco().LeaveIndex = value;
		}
	}

	private IFocusObject_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFocusObject 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFocusObject_SetValue());
	}

	public static IFocusObject Create(Aki.TDConfigMgr.Action.Fb.IFocusObject? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFocusObject
		{
			FbInstance = instance
		};
	}

	public static IFocusObject CreateFromSetValue(IFocusObject_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFocusObject
		{
			PocoInterface = value
		};
	}

	public IFocusObject_SetValue ToSetValue()
	{
		return new IFocusObject_SetValue
		{
			RotationConfig = RotationConfig,
			CameraConfig = CameraConfig,
			LeaveIndex = LeaveIndex
		};
	}
}
