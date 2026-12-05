namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlotModeUiStyleLevelDT
{
	public EPlotModeUiStyleType Type { get; set; }

	public TUiStyleOfLevelDUnion UiStyle { get; set; }

	public IPlotModeUiStyleLevelDT()
	{
		Type = EPlotModeUiStyleType.LevelD;
		UiStyle = null;
	}
}
