using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlotRenderConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlotRenderConfig Instance;

	public virtual string? RenderDa => Instance.RenderDa;

	public static IPlotRenderConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlotRenderConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlotRenderConfig
		{
			Instance = instance.Value
		};
	}
}
