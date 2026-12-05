using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowTextConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowTextConfig? FbInstance;

	protected IFlowTextConfig_SetValue? PocoInterface;

	public virtual string Text
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Text;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Text;
		}
		set
		{
			GetOrCreatePoco().Text = value;
		}
	}

	public virtual string? PlotLineKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlotLineKey;
			}
			return PocoInterface?.PlotLineKey;
		}
		set
		{
			GetOrCreatePoco().PlotLineKey = value;
		}
	}

	public virtual string StringKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StringKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.StringKey;
		}
		set
		{
			GetOrCreatePoco().StringKey = value;
		}
	}

	public virtual int FlowListId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlowListId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FlowListId;
		}
		set
		{
			GetOrCreatePoco().FlowListId = value;
		}
	}

	public virtual bool? IsNoPlotText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNoPlotText;
			}
			return PocoInterface?.IsNoPlotText;
		}
		set
		{
			GetOrCreatePoco().IsNoPlotText = value;
		}
	}

	private IFlowTextConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowTextConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowTextConfig_SetValue());
	}

	public static IFlowTextConfig Create(Aki.TDConfigMgr.Action.Fb.IFlowTextConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowTextConfig
		{
			FbInstance = instance
		};
	}

	public static IFlowTextConfig CreateFromSetValue(IFlowTextConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowTextConfig
		{
			PocoInterface = value
		};
	}

	public IFlowTextConfig_SetValue ToSetValue()
	{
		return new IFlowTextConfig_SetValue
		{
			Text = Text,
			PlotLineKey = PlotLineKey,
			StringKey = StringKey,
			FlowListId = FlowListId,
			IsNoPlotText = IsNoPlotText
		};
	}
}
