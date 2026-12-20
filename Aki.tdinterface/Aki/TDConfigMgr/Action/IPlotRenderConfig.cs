using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlotRenderConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPlotRenderConfig? FbInstance;

	protected IPlotRenderConfig_SetValue? PocoInterface;

	public virtual string? RenderDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RenderDa;
			}
			return PocoInterface?.RenderDa;
		}
		set
		{
			GetOrCreatePoco().RenderDa = value;
		}
	}

	private IPlotRenderConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlotRenderConfig_SetValue());
	}

	public static IPlotRenderConfig Create(Aki.TDConfigMgr.Action.Fb.IPlotRenderConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlotRenderConfig
		{
			FbInstance = instance
		};
	}

	public static IPlotRenderConfig CreateFromSetValue(IPlotRenderConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlotRenderConfig
		{
			PocoInterface = value
		};
	}

	public IPlotRenderConfig_SetValue ToSetValue()
	{
		return new IPlotRenderConfig_SetValue
		{
			RenderDa = RenderDa
		};
	}
}
