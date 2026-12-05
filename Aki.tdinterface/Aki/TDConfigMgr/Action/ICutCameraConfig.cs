using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICutCameraConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ICutCameraConfig? FbInstance;

	protected ICutCameraConfig_SetValue? PocoInterface;

	private ICameraParams _CameraParamsCache;

	private bool _CameraParamsInited;

	private PlayFlow _CutFlowCache;

	private bool _CutFlowInited;

	private ICutCameraTimeParams _CutTimeParamsCache;

	private bool _CutTimeParamsInited;

	public virtual ICameraParams CameraParams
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
				_CameraParamsCache = ICameraParams.Create(FbInstance.CameraParams);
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

	public virtual PlayFlow? CutFlow
	{
		get
		{
			if (_CutFlowInited)
			{
				return _CutFlowCache;
			}
			_CutFlowInited = true;
			if (FbInstance != null)
			{
				_CutFlowCache = PlayFlow.Create(FbInstance.CutFlow);
			}
			else
			{
				_CutFlowCache = PocoInterface?.CutFlow;
			}
			return _CutFlowCache;
		}
		set
		{
			GetOrCreatePoco().CutFlow = value;
			_CutFlowInited = false;
		}
	}

	public virtual ICutCameraTimeParams? CutTimeParams
	{
		get
		{
			if (_CutTimeParamsInited)
			{
				return _CutTimeParamsCache;
			}
			_CutTimeParamsInited = true;
			if (FbInstance != null)
			{
				_CutTimeParamsCache = ICutCameraTimeParams.Create(FbInstance.CutTimeParams);
			}
			else
			{
				_CutTimeParamsCache = PocoInterface?.CutTimeParams;
			}
			return _CutTimeParamsCache;
		}
		set
		{
			GetOrCreatePoco().CutTimeParams = value;
			_CutTimeParamsInited = false;
		}
	}

	private ICutCameraConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICutCameraConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICutCameraConfig_SetValue());
	}

	public static ICutCameraConfig Create(Aki.TDConfigMgr.Action.Fb.ICutCameraConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICutCameraConfig
		{
			FbInstance = instance
		};
	}

	public static ICutCameraConfig CreateFromSetValue(ICutCameraConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICutCameraConfig
		{
			PocoInterface = value
		};
	}

	public ICutCameraConfig_SetValue ToSetValue()
	{
		return new ICutCameraConfig_SetValue
		{
			CameraParams = CameraParams,
			CutFlow = CutFlow,
			CutTimeParams = CutTimeParams
		};
	}
}
