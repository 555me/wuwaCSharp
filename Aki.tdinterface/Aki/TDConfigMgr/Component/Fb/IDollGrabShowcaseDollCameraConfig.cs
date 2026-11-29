using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollGrabShowcaseDollCameraConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabShowcaseDollCameraConfig Instance;

	private IShowcaseFullViewCameraConfig? _FullViewCameraCache;

	private bool _FullViewCameraInited;

	private IDollComboCamera? _DollCameraCache;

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
			_FullViewCameraCache = IShowcaseFullViewCameraConfig.Create(Instance.FullViewCamera);
			return _FullViewCameraCache;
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
			_DollCameraCache = IDollComboCamera.Create(Instance.DollCamera);
			return _DollCameraCache;
		}
	}

	public static IDollGrabShowcaseDollCameraConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabShowcaseDollCameraConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrabShowcaseDollCameraConfig
		{
			Instance = instance.Value
		};
	}
}
