using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechEscortPoint
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechEscortPoint Instance;

	private Aki.TDConfigMgr.Action.IEnterMovieCameraType _MovieCameraCache;

	private bool _MovieCameraInited;

	public virtual int SplinePointIndex => Instance.SplinePointIndex;

	public virtual float ForwardOffset => Instance.ForwardOffset;

	public virtual float Radius => Instance.Radius;

	public virtual float Angle => Instance.Angle;

	public virtual Aki.TDConfigMgr.Action.IEnterMovieCameraType MovieCamera
	{
		get
		{
			if (_MovieCameraInited)
			{
				return _MovieCameraCache;
			}
			_MovieCameraInited = true;
			_MovieCameraCache = ActionReadHelper.ReadIMechEscortPoint_MovieCamera(Instance);
			return _MovieCameraCache;
		}
	}

	public static IMechEscortPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechEscortPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechEscortPoint
		{
			Instance = instance.Value
		};
	}
}
