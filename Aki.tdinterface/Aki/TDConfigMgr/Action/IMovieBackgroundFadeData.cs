using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMovieBackgroundFadeData
{
	protected Aki.TDConfigMgr.Action.Fb.IMovieBackgroundFadeData? FbInstance;

	protected IMovieBackgroundFadeData_SetValue? PocoInterface;

	public virtual EMovieBackgroundType FadeInBackgroundType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInBackgroundType;
			}
			if (PocoInterface == null)
			{
				return EMovieBackgroundType.White;
			}
			return PocoInterface.FadeInBackgroundType;
		}
		set
		{
			GetOrCreatePoco().FadeInBackgroundType = value;
		}
	}

	public virtual EMovieBackgroundType FadeOutBackgroundType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutBackgroundType;
			}
			if (PocoInterface == null)
			{
				return EMovieBackgroundType.White;
			}
			return PocoInterface.FadeOutBackgroundType;
		}
		set
		{
			GetOrCreatePoco().FadeOutBackgroundType = value;
		}
	}

	private IMovieBackgroundFadeData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMovieBackgroundFadeData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMovieBackgroundFadeData_SetValue());
	}

	public static IMovieBackgroundFadeData Create(Aki.TDConfigMgr.Action.Fb.IMovieBackgroundFadeData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMovieBackgroundFadeData
		{
			FbInstance = instance
		};
	}

	public static IMovieBackgroundFadeData CreateFromSetValue(IMovieBackgroundFadeData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMovieBackgroundFadeData
		{
			PocoInterface = value
		};
	}

	public IMovieBackgroundFadeData_SetValue ToSetValue()
	{
		return new IMovieBackgroundFadeData_SetValue
		{
			FadeInBackgroundType = FadeInBackgroundType,
			FadeOutBackgroundType = FadeOutBackgroundType
		};
	}
}
