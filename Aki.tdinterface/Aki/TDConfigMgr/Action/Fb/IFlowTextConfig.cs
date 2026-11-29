using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowTextConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowTextConfig Instance;

	public virtual string Text => Instance.Text;

	public virtual string? PlotLineKey => Instance.PlotLineKey;

	public virtual string StringKey => Instance.StringKey;

	public virtual int FlowListId => Instance.FlowListId;

	public virtual bool? IsNoPlotText
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsNoPlotText;
		}
	}

	public static IFlowTextConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowTextConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowTextConfig
		{
			Instance = instance.Value
		};
	}
}
