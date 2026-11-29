using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMovieModeFadeOutMaskConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMovieModeFadeOutMaskConfig? FbInstance;

	protected IMovieModeFadeOutMaskConfig_SetValue? PocoInterface;

	public virtual bool? IsEnableMask
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnableMask;
			}
			return PocoInterface?.IsEnableMask;
		}
		set
		{
			GetOrCreatePoco().IsEnableMask = value;
		}
	}

	public virtual float? TransitionTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionTime;
			}
			return PocoInterface?.TransitionTime;
		}
		set
		{
			GetOrCreatePoco().TransitionTime = value;
		}
	}

	private IMovieModeFadeOutMaskConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMovieModeFadeOutMaskConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMovieModeFadeOutMaskConfig_SetValue());
	}

	public static IMovieModeFadeOutMaskConfig Create(Aki.TDConfigMgr.Action.Fb.IMovieModeFadeOutMaskConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMovieModeFadeOutMaskConfig
		{
			FbInstance = instance
		};
	}

	public static IMovieModeFadeOutMaskConfig CreateFromSetValue(IMovieModeFadeOutMaskConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMovieModeFadeOutMaskConfig
		{
			PocoInterface = value
		};
	}

	public IMovieModeFadeOutMaskConfig_SetValue ToSetValue()
	{
		return new IMovieModeFadeOutMaskConfig_SetValue
		{
			IsEnableMask = IsEnableMask,
			TransitionTime = TransitionTime
		};
	}
}
