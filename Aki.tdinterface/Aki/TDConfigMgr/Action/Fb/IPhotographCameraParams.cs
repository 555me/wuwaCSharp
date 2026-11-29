using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhotographCameraParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhotographCameraParams Instance;

	private IPhotographCameraTransformAbsolute? _CameraTransformCache;

	private bool _CameraTransformInited;

	public virtual IPhotographCameraTransformAbsolute? CameraTransform
	{
		get
		{
			if (_CameraTransformInited)
			{
				return _CameraTransformCache;
			}
			_CameraTransformInited = true;
			_CameraTransformCache = IPhotographCameraTransformAbsolute.Create(Instance.CameraTransform);
			return _CameraTransformCache;
		}
	}

	public virtual float? Fov
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Fov;
		}
	}

	public static IPhotographCameraParams Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhotographCameraParams? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographCameraParams
		{
			Instance = instance.Value
		};
	}
}
