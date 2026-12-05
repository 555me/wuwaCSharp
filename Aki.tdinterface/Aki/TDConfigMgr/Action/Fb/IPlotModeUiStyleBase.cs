using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlotModeUiStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlotModeUiStyleBase Instance;

	public virtual EPlotModeUiStyleType Type => (EPlotModeUiStyleType)Instance.Type;

	public static IPlotModeUiStyleBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlotModeUiStyleBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlotModeUiStyleBase
		{
			Instance = instance.Value
		};
	}
}
