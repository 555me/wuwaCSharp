namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubPlotModeBaseT
{
	public ESubPlotModeType Type { get; set; }

	public ISubPlotModeBaseT()
	{
		Type = ESubPlotModeType.PromptWithProfilePic;
	}
}
