using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayMovieEndFadeInScreenBase
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayMovieEndFadeInScreenBase? FbInstance;

	protected IPlayMovieEndFadeInScreenBase_SetValue? PocoInterface;

	public virtual EPlayMovieEndFadeInScreenType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayMovieEndFadeInScreenType.Black;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayMovieEndFadeInScreenBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayMovieEndFadeInScreenBase_SetValue());
	}

	public static IPlayMovieEndFadeInScreenBase Create(Aki.TDConfigMgr.Action.Fb.IPlayMovieEndFadeInScreenBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreenBase
		{
			FbInstance = instance
		};
	}

	public static IPlayMovieEndFadeInScreenBase CreateFromSetValue(IPlayMovieEndFadeInScreenBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreenBase
		{
			PocoInterface = value
		};
	}

	public IPlayMovieEndFadeInScreenBase_SetValue ToSetValue()
	{
		return new IPlayMovieEndFadeInScreenBase_SetValue
		{
			Type = Type
		};
	}
}
