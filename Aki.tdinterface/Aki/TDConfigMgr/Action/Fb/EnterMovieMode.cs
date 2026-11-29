using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnterMovieMode : ActionParams
{
	private IEnterMovieMode Instance;

	private IMovieCameraConfig? _MovieCameraConfigCache;

	private bool _MovieCameraConfigInited;

	private IEnableFuncConfig? _EnableFuncConfigCache;

	private bool _EnableFuncConfigInited;

	private Aki.TDConfigMgr.Action.IEnterMovieModeDurationType _DurationTypeCache;

	private bool _DurationTypeInited;

	public virtual IMovieCameraConfig? MovieCameraConfig
	{
		get
		{
			if (_MovieCameraConfigInited)
			{
				return _MovieCameraConfigCache;
			}
			_MovieCameraConfigInited = true;
			_MovieCameraConfigCache = IMovieCameraConfig.Create(Instance.MovieCameraConfig);
			return _MovieCameraConfigCache;
		}
	}

	public virtual IEnableFuncConfig? EnableFuncConfig
	{
		get
		{
			if (_EnableFuncConfigInited)
			{
				return _EnableFuncConfigCache;
			}
			_EnableFuncConfigInited = true;
			_EnableFuncConfigCache = IEnableFuncConfig.Create(Instance.EnableFuncConfig);
			return _EnableFuncConfigCache;
		}
	}

	public virtual float? BorderAnimDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.BorderAnimDuration;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IEnterMovieModeDurationType DurationType
	{
		get
		{
			if (_DurationTypeInited)
			{
				return _DurationTypeCache;
			}
			_DurationTypeInited = true;
			_DurationTypeCache = ActionReadHelper.ReadEnterMovieMode_DurationType(Instance);
			return _DurationTypeCache;
		}
	}

	public virtual bool? AutoExitInFlow
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.AutoExitInFlow;
		}
	}

	public static EnterMovieMode Create(IEnterMovieMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnterMovieMode
		{
			Instance = instance.Value
		};
	}
}
