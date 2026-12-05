using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMovieCameraConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMovieCameraConfig? FbInstance;

	protected IMovieCameraConfig_SetValue? PocoInterface;

	public virtual IEnterMovieCameraType MovieCameraType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MovieCameraType;
			}
			return PocoInterface?.MovieCameraType;
		}
		set
		{
			GetOrCreatePoco().MovieCameraType = value;
		}
	}

	private IMovieCameraConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMovieCameraConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMovieCameraConfig_SetValue());
	}

	public static IMovieCameraConfig Create(Aki.TDConfigMgr.Action.Fb.IMovieCameraConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMovieCameraConfig
		{
			FbInstance = instance
		};
	}

	public static IMovieCameraConfig CreateFromSetValue(IMovieCameraConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMovieCameraConfig
		{
			PocoInterface = value
		};
	}

	public IMovieCameraConfig_SetValue ToSetValue()
	{
		return new IMovieCameraConfig_SetValue
		{
			MovieCameraType = MovieCameraType
		};
	}
}
