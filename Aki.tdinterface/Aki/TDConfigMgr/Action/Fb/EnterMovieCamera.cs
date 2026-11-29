using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnterMovieCamera : ActionParams
{
	private IEnterMovieCamera Instance;

	private Aki.TDConfigMgr.Action.IEnterMovieCameraType _MovieCameraConfigCache;

	private bool _MovieCameraConfigInited;

	public virtual Aki.TDConfigMgr.Action.IEnterMovieCameraType MovieCameraConfig
	{
		get
		{
			if (_MovieCameraConfigInited)
			{
				return _MovieCameraConfigCache;
			}
			_MovieCameraConfigInited = true;
			_MovieCameraConfigCache = ActionReadHelper.ReadEnterMovieCamera_MovieCameraConfig(Instance);
			return _MovieCameraConfigCache;
		}
	}

	public static EnterMovieCamera Create(IEnterMovieCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnterMovieCamera
		{
			Instance = instance.Value
		};
	}
}
