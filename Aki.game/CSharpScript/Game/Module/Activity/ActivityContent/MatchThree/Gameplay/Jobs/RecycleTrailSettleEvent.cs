namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct RecycleTrailSettleEvent(int chargerCount, int hourglassCount, int turnGain)
{
	public int ChargerCount = chargerCount;

	public int HourglassCount = hourglassCount;

	public int TurnGain = turnGain;
}
