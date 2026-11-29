using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IShowcaseFullViewCameraConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IShowcaseFullViewCameraConfig? FbInstance;

	protected IShowcaseFullViewCameraConfig_SetValue? PocoInterface;

	private PosAndRot _PosAndRotCache;

	private bool _PosAndRotInited;

	public virtual float Fov
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Fov;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Fov;
		}
		set
		{
			GetOrCreatePoco().Fov = value;
		}
	}

	public virtual PosAndRot PosAndRot
	{
		get
		{
			if (_PosAndRotInited)
			{
				return _PosAndRotCache;
			}
			_PosAndRotInited = true;
			if (FbInstance != null)
			{
				_PosAndRotCache = PosAndRot.Create(FbInstance.PosAndRot);
			}
			else
			{
				_PosAndRotCache = PocoInterface?.PosAndRot;
			}
			return _PosAndRotCache;
		}
		set
		{
			GetOrCreatePoco().PosAndRot = value;
			_PosAndRotInited = false;
		}
	}

	private IShowcaseFullViewCameraConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowcaseFullViewCameraConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowcaseFullViewCameraConfig_SetValue());
	}

	public static IShowcaseFullViewCameraConfig Create(Aki.TDConfigMgr.Component.Fb.IShowcaseFullViewCameraConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowcaseFullViewCameraConfig
		{
			FbInstance = instance
		};
	}

	public static IShowcaseFullViewCameraConfig CreateFromSetValue(IShowcaseFullViewCameraConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowcaseFullViewCameraConfig
		{
			PocoInterface = value
		};
	}

	public IShowcaseFullViewCameraConfig_SetValue ToSetValue()
	{
		return new IShowcaseFullViewCameraConfig_SetValue
		{
			Fov = Fov,
			PosAndRot = PosAndRot
		};
	}
}
