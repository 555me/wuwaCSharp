using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFocusObject
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFocusObject Instance;

	private IFocusObjectRotationConfig? _RotationConfigCache;

	private bool _RotationConfigInited;

	private IFocusObjectCameraConfig? _CameraConfigCache;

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
			_RotationConfigCache = IFocusObjectRotationConfig.Create(Instance.RotationConfig);
			return _RotationConfigCache;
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
			_CameraConfigCache = IFocusObjectCameraConfig.Create(Instance.CameraConfig);
			return _CameraConfigCache;
		}
	}

	public virtual int? LeaveIndex
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.LeaveIndex;
		}
	}

	public static IFocusObject Create(Aki.UniverseEditor.Interface.Fbs.Action.IFocusObject? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFocusObject
		{
			Instance = instance.Value
		};
	}
}
