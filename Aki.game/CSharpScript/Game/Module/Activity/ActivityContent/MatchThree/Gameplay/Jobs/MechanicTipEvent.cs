namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct MechanicTipEvent(string textId, int remainingRounds, int generateCount)
{
	public string TextId = textId;

	public int RemainingRounds = remainingRounds;

	public int GenerateCount = generateCount;
}
