namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGamePadInteractVibrationT
{
	public string LongPressingEffect { get; set; }

	public string LongPressFinishedEffect { get; set; }

	public IGamePadInteractVibrationT()
	{
		LongPressingEffect = null;
		LongPressFinishedEffect = null;
	}
}
