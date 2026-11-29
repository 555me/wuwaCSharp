using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlotFilmModeConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPlotFilmModeConfig? FbInstance;

	protected IPlotFilmModeConfig_SetValue? PocoInterface;

	public virtual bool? IsAdaptFilmAspectRatio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAdaptFilmAspectRatio;
			}
			return PocoInterface?.IsAdaptFilmAspectRatio;
		}
		set
		{
			GetOrCreatePoco().IsAdaptFilmAspectRatio = value;
		}
	}

	private IPlotFilmModeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlotFilmModeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlotFilmModeConfig_SetValue());
	}

	public static IPlotFilmModeConfig Create(Aki.TDConfigMgr.Action.Fb.IPlotFilmModeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlotFilmModeConfig
		{
			FbInstance = instance
		};
	}

	public static IPlotFilmModeConfig CreateFromSetValue(IPlotFilmModeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlotFilmModeConfig
		{
			PocoInterface = value
		};
	}

	public IPlotFilmModeConfig_SetValue ToSetValue()
	{
		return new IPlotFilmModeConfig_SetValue
		{
			IsAdaptFilmAspectRatio = IsAdaptFilmAspectRatio
		};
	}
}
