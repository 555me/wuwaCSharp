using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubPlotModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubPlotModeBase Instance;

	public virtual ESubPlotModeType Type => (ESubPlotModeType)Instance.Type;

	public static ISubPlotModeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubPlotModeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubPlotModeBase
		{
			Instance = instance.Value
		};
	}
}
