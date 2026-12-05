using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnterMovieMode : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnterMovieMode? FbInstance;

	protected EnterMovieMode_SetValue? PocoInterface;

	private IMovieCameraConfig _MovieCameraConfigCache;

	private bool _MovieCameraConfigInited;

	private IEnableFuncConfig _EnableFuncConfigCache;

	private bool _EnableFuncConfigInited;

	public virtual IMovieCameraConfig? MovieCameraConfig
	{
		get
		{
			if (_MovieCameraConfigInited)
			{
				return _MovieCameraConfigCache;
			}
			_MovieCameraConfigInited = true;
			if (FbInstance != null)
			{
				_MovieCameraConfigCache = IMovieCameraConfig.Create(FbInstance.MovieCameraConfig);
			}
			else
			{
				_MovieCameraConfigCache = PocoInterface?.MovieCameraConfig;
			}
			return _MovieCameraConfigCache;
		}
		set
		{
			GetOrCreatePoco().MovieCameraConfig = value;
			_MovieCameraConfigInited = false;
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
			if (FbInstance != null)
			{
				_EnableFuncConfigCache = IEnableFuncConfig.Create(FbInstance.EnableFuncConfig);
			}
			else
			{
				_EnableFuncConfigCache = PocoInterface?.EnableFuncConfig;
			}
			return _EnableFuncConfigCache;
		}
		set
		{
			GetOrCreatePoco().EnableFuncConfig = value;
			_EnableFuncConfigInited = false;
		}
	}

	public virtual float? BorderAnimDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BorderAnimDuration;
			}
			return PocoInterface?.BorderAnimDuration;
		}
		set
		{
			GetOrCreatePoco().BorderAnimDuration = value;
		}
	}

	public virtual IEnterMovieModeDurationType? DurationType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DurationType;
			}
			return PocoInterface?.DurationType;
		}
		set
		{
			GetOrCreatePoco().DurationType = value;
		}
	}

	public virtual bool? AutoExitInFlow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoExitInFlow;
			}
			return PocoInterface?.AutoExitInFlow;
		}
		set
		{
			GetOrCreatePoco().AutoExitInFlow = value;
		}
	}

	private EnterMovieMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnterMovieMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnterMovieMode_SetValue());
	}

	public static EnterMovieMode Create(Aki.TDConfigMgr.Action.Fb.EnterMovieMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnterMovieMode
		{
			FbInstance = instance
		};
	}

	public static EnterMovieMode CreateFromSetValue(EnterMovieMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnterMovieMode
		{
			PocoInterface = value
		};
	}

	public EnterMovieMode_SetValue ToSetValue()
	{
		return new EnterMovieMode_SetValue
		{
			MovieCameraConfig = MovieCameraConfig,
			EnableFuncConfig = EnableFuncConfig,
			BorderAnimDuration = BorderAnimDuration,
			DurationType = DurationType,
			AutoExitInFlow = AutoExitInFlow
		};
	}
}
