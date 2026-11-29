using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraData Instance;

	private IFlowTemplateMode? _CameraCache;

	private bool _CameraInited;

	private SetCameraAnim? _CameraAnimCache;

	private bool _CameraAnimInited;

	public virtual IFlowTemplateMode Camera
	{
		get
		{
			if (_CameraInited)
			{
				return _CameraCache;
			}
			_CameraInited = true;
			_CameraCache = IFlowTemplateMode.Create(Instance.Camera);
			return _CameraCache;
		}
	}

	public virtual SetCameraAnim? CameraAnim
	{
		get
		{
			if (_CameraAnimInited)
			{
				return _CameraAnimCache;
			}
			_CameraAnimInited = true;
			_CameraAnimCache = SetCameraAnim.Create(Instance.CameraAnim);
			return _CameraAnimCache;
		}
	}

	public static ICameraData Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraData
		{
			Instance = instance.Value
		};
	}
}
