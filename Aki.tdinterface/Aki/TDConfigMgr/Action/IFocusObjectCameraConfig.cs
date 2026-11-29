using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFocusObjectCameraConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IFocusObjectCameraConfig? FbInstance;

	protected IFocusObjectCameraConfig_SetValue? PocoInterface;

	private ICameraParams _CameraConfigCache;

	private bool _CameraConfigInited;

	public virtual ICameraParams CameraConfig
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
				_CameraConfigCache = ICameraParams.Create(FbInstance.CameraConfig);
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

	public virtual float? BlendInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlendInTime;
			}
			return PocoInterface?.BlendInTime;
		}
		set
		{
			GetOrCreatePoco().BlendInTime = value;
		}
	}

	private IFocusObjectCameraConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFocusObjectCameraConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFocusObjectCameraConfig_SetValue());
	}

	public static IFocusObjectCameraConfig Create(Aki.TDConfigMgr.Action.Fb.IFocusObjectCameraConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFocusObjectCameraConfig
		{
			FbInstance = instance
		};
	}

	public static IFocusObjectCameraConfig CreateFromSetValue(IFocusObjectCameraConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFocusObjectCameraConfig
		{
			PocoInterface = value
		};
	}

	public IFocusObjectCameraConfig_SetValue ToSetValue()
	{
		return new IFocusObjectCameraConfig_SetValue
		{
			CameraConfig = CameraConfig,
			BlendInTime = BlendInTime
		};
	}
}
