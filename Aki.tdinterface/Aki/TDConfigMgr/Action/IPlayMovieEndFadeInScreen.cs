using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayMovieEndFadeInScreen
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayMovieEndFadeInScreen? FbInstance;

	protected IPlayMovieEndFadeInScreen_SetValue? PocoInterface;

	private IPlayMovieEndFadeInScreenBlack _FadeInConfigCache;

	private bool _FadeInConfigInited;

	public virtual IPlayMovieEndFadeInScreenBlack FadeInConfig
	{
		get
		{
			if (_FadeInConfigInited)
			{
				return _FadeInConfigCache;
			}
			_FadeInConfigInited = true;
			if (FbInstance != null)
			{
				_FadeInConfigCache = IPlayMovieEndFadeInScreenBlack.Create(FbInstance.FadeInConfig);
			}
			else
			{
				_FadeInConfigCache = PocoInterface?.FadeInConfig;
			}
			return _FadeInConfigCache;
		}
		set
		{
			GetOrCreatePoco().FadeInConfig = value;
			_FadeInConfigInited = false;
		}
	}

	private IPlayMovieEndFadeInScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayMovieEndFadeInScreen_SetValue());
	}

	public static IPlayMovieEndFadeInScreen Create(Aki.TDConfigMgr.Action.Fb.IPlayMovieEndFadeInScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreen
		{
			FbInstance = instance
		};
	}

	public static IPlayMovieEndFadeInScreen CreateFromSetValue(IPlayMovieEndFadeInScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreen
		{
			PocoInterface = value
		};
	}

	public IPlayMovieEndFadeInScreen_SetValue ToSetValue()
	{
		return new IPlayMovieEndFadeInScreen_SetValue
		{
			FadeInConfig = FadeInConfig
		};
	}
}
