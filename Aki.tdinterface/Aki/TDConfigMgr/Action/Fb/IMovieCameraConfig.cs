using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMovieCameraConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMovieCameraConfig Instance;

	private Aki.TDConfigMgr.Action.IEnterMovieCameraType _MovieCameraTypeCache;

	private bool _MovieCameraTypeInited;

	public virtual Aki.TDConfigMgr.Action.IEnterMovieCameraType MovieCameraType
	{
		get
		{
			if (_MovieCameraTypeInited)
			{
				return _MovieCameraTypeCache;
			}
			_MovieCameraTypeInited = true;
			_MovieCameraTypeCache = ActionReadHelper.ReadIMovieCameraConfig_MovieCameraType(Instance);
			return _MovieCameraTypeCache;
		}
	}

	public static IMovieCameraConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMovieCameraConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMovieCameraConfig
		{
			Instance = instance.Value
		};
	}
}
