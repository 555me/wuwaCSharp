using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayMovieEndFadeInScreenBlack : IPlayMovieEndFadeInScreenBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayMovieEndFadeInScreenBlack? FbInstance;

	protected new IPlayMovieEndFadeInScreenBlack_SetValue? PocoInterface;

	public override EPlayMovieEndFadeInScreenType Type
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

	public virtual EFadeInScreenShowType ScreenType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScreenType;
			}
			if (PocoInterface == null)
			{
				return EFadeInScreenShowType.White;
			}
			return PocoInterface.ScreenType;
		}
		set
		{
			GetOrCreatePoco().ScreenType = value;
		}
	}

	private IPlayMovieEndFadeInScreenBlack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayMovieEndFadeInScreenBlack_SetValue());
	}

	public static IPlayMovieEndFadeInScreenBlack Create(Aki.TDConfigMgr.Action.Fb.IPlayMovieEndFadeInScreenBlack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreenBlack
		{
			FbInstance = instance
		};
	}

	public static IPlayMovieEndFadeInScreenBlack CreateFromSetValue(IPlayMovieEndFadeInScreenBlack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreenBlack
		{
			PocoInterface = value
		};
	}

	public new IPlayMovieEndFadeInScreenBlack_SetValue ToSetValue()
	{
		return new IPlayMovieEndFadeInScreenBlack_SetValue
		{
			Type = Type,
			ScreenType = ScreenType
		};
	}
}
