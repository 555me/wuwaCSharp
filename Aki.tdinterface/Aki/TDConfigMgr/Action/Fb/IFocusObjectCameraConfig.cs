using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFocusObjectCameraConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFocusObjectCameraConfig Instance;

	private ICameraParams? _CameraConfigCache;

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
			_CameraConfigCache = ICameraParams.Create(Instance.CameraConfig);
			return _CameraConfigCache;
		}
	}

	public virtual float? BlendInTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.BlendInTime;
		}
	}

	public static IFocusObjectCameraConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IFocusObjectCameraConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFocusObjectCameraConfig
		{
			Instance = instance.Value
		};
	}
}
