namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITimerUiConfigT
{
	public ETimerUiType UiType { get; set; }

	public string TidTitle { get; set; }

	public ITimerUiConfigT()
	{
		UiType = ETimerUiType.Default;
		TidTitle = null;
	}
}
