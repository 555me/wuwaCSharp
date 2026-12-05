using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhotographConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPhotographConfig? FbInstance;

	protected IPhotographConfig_SetValue? PocoInterface;

	private IPhotographPlayerPerform _PlayerPerformCache;

	private bool _PlayerPerformInited;

	private IPhotographCameraParams _CameraParamsCache;

	private bool _CameraParamsInited;

	public virtual List<int>? PhotoTargets
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhotoTargets;
			}
			return PocoInterface?.PhotoTargets;
		}
		set
		{
			GetOrCreatePoco().PhotoTargets = value;
		}
	}

	public virtual IPhotographPlayerPerform? PlayerPerform
	{
		get
		{
			if (_PlayerPerformInited)
			{
				return _PlayerPerformCache;
			}
			_PlayerPerformInited = true;
			if (FbInstance != null)
			{
				_PlayerPerformCache = IPhotographPlayerPerform.Create(FbInstance.PlayerPerform);
			}
			else
			{
				_PlayerPerformCache = PocoInterface?.PlayerPerform;
			}
			return _PlayerPerformCache;
		}
		set
		{
			GetOrCreatePoco().PlayerPerform = value;
			_PlayerPerformInited = false;
		}
	}

	public virtual IPhotographCameraParams? CameraParams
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
				_CameraParamsCache = IPhotographCameraParams.Create(FbInstance.CameraParams);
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

	private IPhotographConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographConfig_SetValue());
	}

	public static IPhotographConfig Create(Aki.TDConfigMgr.Action.Fb.IPhotographConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographConfig
		{
			FbInstance = instance
		};
	}

	public static IPhotographConfig CreateFromSetValue(IPhotographConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographConfig
		{
			PocoInterface = value
		};
	}

	public IPhotographConfig_SetValue ToSetValue()
	{
		return new IPhotographConfig_SetValue
		{
			PhotoTargets = PhotoTargets,
			PlayerPerform = PlayerPerform,
			CameraParams = CameraParams
		};
	}
}
