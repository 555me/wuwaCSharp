using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollGrabShowcaseDollCameraConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDollGrabShowcaseDollCameraConfig? FbInstance;

	protected IDollGrabShowcaseDollCameraConfig_SetValue? PocoInterface;

	private IShowcaseFullViewCameraConfig _FullViewCameraCache;

	private bool _FullViewCameraInited;

	private IDollComboCamera _DollCameraCache;

	private bool _DollCameraInited;

	public virtual IShowcaseFullViewCameraConfig FullViewCamera
	{
		get
		{
			if (_FullViewCameraInited)
			{
				return _FullViewCameraCache;
			}
			_FullViewCameraInited = true;
			if (FbInstance != null)
			{
				_FullViewCameraCache = IShowcaseFullViewCameraConfig.Create(FbInstance.FullViewCamera);
			}
			else
			{
				_FullViewCameraCache = PocoInterface?.FullViewCamera;
			}
			return _FullViewCameraCache;
		}
		set
		{
			GetOrCreatePoco().FullViewCamera = value;
			_FullViewCameraInited = false;
		}
	}

	public virtual IDollComboCamera DollCamera
	{
		get
		{
			if (_DollCameraInited)
			{
				return _DollCameraCache;
			}
			_DollCameraInited = true;
			if (FbInstance != null)
			{
				_DollCameraCache = IDollComboCamera.Create(FbInstance.DollCamera);
			}
			else
			{
				_DollCameraCache = PocoInterface?.DollCamera;
			}
			return _DollCameraCache;
		}
		set
		{
			GetOrCreatePoco().DollCamera = value;
			_DollCameraInited = false;
		}
	}

	private IDollGrabShowcaseDollCameraConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrabShowcaseDollCameraConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrabShowcaseDollCameraConfig_SetValue());
	}

	public static IDollGrabShowcaseDollCameraConfig Create(Aki.TDConfigMgr.Component.Fb.IDollGrabShowcaseDollCameraConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrabShowcaseDollCameraConfig
		{
			FbInstance = instance
		};
	}

	public static IDollGrabShowcaseDollCameraConfig CreateFromSetValue(IDollGrabShowcaseDollCameraConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrabShowcaseDollCameraConfig
		{
			PocoInterface = value
		};
	}

	public IDollGrabShowcaseDollCameraConfig_SetValue ToSetValue()
	{
		return new IDollGrabShowcaseDollCameraConfig_SetValue
		{
			FullViewCamera = FullViewCamera,
			DollCamera = DollCamera
		};
	}
}
