namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeTimerT
{
	public ETimerType TimerType { get; set; }

	public TChangeTimerUnion ChangeType { get; set; }

	public IChangeTimerT()
	{
		TimerType = ETimerType.CountDownChallenge;
		ChangeType = null;
	}
}
