using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class OpenQuickHackSystem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.OpenQuickHackSystem? FbInstance;

	protected OpenQuickHackSystem_SetValue? PocoInterface;

	private IOpenQuickHackCameraConfig _CameraConfigCache;

	private bool _CameraConfigInited;

	public virtual int DeviceId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DeviceId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DeviceId;
		}
		set
		{
			GetOrCreatePoco().DeviceId = value;
		}
	}

	public virtual List<int>? Entities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Entities;
			}
			return PocoInterface?.Entities;
		}
		set
		{
			GetOrCreatePoco().Entities = value;
		}
	}

	public virtual IOpenQuickHackCameraConfig? CameraConfig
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
				_CameraConfigCache = IOpenQuickHackCameraConfig.Create(FbInstance.CameraConfig);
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

	private OpenQuickHackSystem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("OpenQuickHackSystem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new OpenQuickHackSystem_SetValue());
	}

	public static OpenQuickHackSystem Create(Aki.TDConfigMgr.Action.Fb.OpenQuickHackSystem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new OpenQuickHackSystem
		{
			FbInstance = instance
		};
	}

	public static OpenQuickHackSystem CreateFromSetValue(OpenQuickHackSystem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new OpenQuickHackSystem
		{
			PocoInterface = value
		};
	}

	public OpenQuickHackSystem_SetValue ToSetValue()
	{
		return new OpenQuickHackSystem_SetValue
		{
			DeviceId = DeviceId,
			Entities = Entities,
			CameraConfig = CameraConfig
		};
	}
}
