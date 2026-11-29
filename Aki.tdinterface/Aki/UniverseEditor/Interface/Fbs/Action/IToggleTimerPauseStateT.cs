namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleTimerPauseStateT
{
	public ETimerType TimerType { get; set; }

	public bool IsPause { get; set; }

	public IToggleTimerPauseStateT()
	{
		TimerType = ETimerType.CountDownChallenge;
		IsPause = false;
	}
}
