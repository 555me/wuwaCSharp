using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExitMovieMode : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExitMovieMode? FbInstance;

	protected ExitMovieMode_SetValue? PocoInterface;

	private IMovieModeFadeOutMaskConfig _FadeOutMaskConfigCache;

	private bool _FadeOutMaskConfigInited;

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

	public virtual IMovieModeFadeOutMaskConfig? FadeOutMaskConfig
	{
		get
		{
			if (_FadeOutMaskConfigInited)
			{
				return _FadeOutMaskConfigCache;
			}
			_FadeOutMaskConfigInited = true;
			if (FbInstance != null)
			{
				_FadeOutMaskConfigCache = IMovieModeFadeOutMaskConfig.Create(FbInstance.FadeOutMaskConfig);
			}
			else
			{
				_FadeOutMaskConfigCache = PocoInterface?.FadeOutMaskConfig;
			}
			return _FadeOutMaskConfigCache;
		}
		set
		{
			GetOrCreatePoco().FadeOutMaskConfig = value;
			_FadeOutMaskConfigInited = false;
		}
	}

	private ExitMovieMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExitMovieMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExitMovieMode_SetValue());
	}

	public static ExitMovieMode Create(Aki.TDConfigMgr.Action.Fb.ExitMovieMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExitMovieMode
		{
			FbInstance = instance
		};
	}

	public static ExitMovieMode CreateFromSetValue(ExitMovieMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExitMovieMode
		{
			PocoInterface = value
		};
	}

	public ExitMovieMode_SetValue ToSetValue()
	{
		return new ExitMovieMode_SetValue
		{
			BorderAnimDuration = BorderAnimDuration,
			DurationType = DurationType,
			FadeOutMaskConfig = FadeOutMaskConfig
		};
	}
}
