using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnterMovieCamera : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnterMovieCamera? FbInstance;

	protected EnterMovieCamera_SetValue? PocoInterface;

	public virtual IEnterMovieCameraType MovieCameraConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MovieCameraConfig;
			}
			return PocoInterface?.MovieCameraConfig;
		}
		set
		{
			GetOrCreatePoco().MovieCameraConfig = value;
		}
	}

	private EnterMovieCamera_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnterMovieCamera 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnterMovieCamera_SetValue());
	}

	public static EnterMovieCamera Create(Aki.TDConfigMgr.Action.Fb.EnterMovieCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnterMovieCamera
		{
			FbInstance = instance
		};
	}

	public static EnterMovieCamera CreateFromSetValue(EnterMovieCamera_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnterMovieCamera
		{
			PocoInterface = value
		};
	}

	public EnterMovieCamera_SetValue ToSetValue()
	{
		return new EnterMovieCamera_SetValue
		{
			MovieCameraConfig = MovieCameraConfig
		};
	}
}
