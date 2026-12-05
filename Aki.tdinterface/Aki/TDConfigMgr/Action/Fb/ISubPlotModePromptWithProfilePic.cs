using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubPlotModePromptWithProfilePic : ISubPlotModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubPlotModePromptWithProfilePic Instance;

	public override ESubPlotModeType Type => (ESubPlotModeType)Instance.Type;

	public static ISubPlotModePromptWithProfilePic Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubPlotModePromptWithProfilePic? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubPlotModePromptWithProfilePic
		{
			Instance = instance.Value
		};
	}
}
