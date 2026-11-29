namespace CSharpScript.Game.Module.DeadRevive;

public class ReviveCooldownData
{
	public int Index = -1;

	public double RemainMilliseconds;

	public TimerHandle? TimerHandle;

	public double LastServerStopTimeStamp;
}
