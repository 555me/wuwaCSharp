using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICutCameraConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICutCameraConfig Instance;

	private ICameraParams? _CameraParamsCache;

	private bool _CameraParamsInited;

	private PlayFlow? _CutFlowCache;

	private bool _CutFlowInited;

	private ICutCameraTimeParams? _CutTimeParamsCache;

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
			_CameraParamsCache = ICameraParams.Create(Instance.CameraParams);
			return _CameraParamsCache;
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
			_CutFlowCache = PlayFlow.Create(Instance.CutFlow);
			return _CutFlowCache;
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
			_CutTimeParamsCache = ICutCameraTimeParams.Create(Instance.CutTimeParams);
			return _CutTimeParamsCache;
		}
	}

	public static ICutCameraConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ICutCameraConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICutCameraConfig
		{
			Instance = instance.Value
		};
	}
}
