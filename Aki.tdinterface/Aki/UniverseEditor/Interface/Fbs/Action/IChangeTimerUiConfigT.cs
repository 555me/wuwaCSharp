namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeTimerUiConfigT
{
	public EChangeTimerUiType UiType { get; set; }

	public IChangeTimerUiConfigT()
	{
		UiType = EChangeTimerUiType.None;
	}
}
