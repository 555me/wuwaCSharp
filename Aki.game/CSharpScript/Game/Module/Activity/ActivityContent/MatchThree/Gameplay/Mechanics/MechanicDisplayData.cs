namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;

public readonly struct MechanicDisplayData(int envId, EPieceType targetType, int remainRounds, int generateCount, bool showRemainTime)
{
	public readonly int EnvId = envId;

	public readonly EPieceType TargetType = targetType;

	public readonly int RemainRounds = remainRounds;

	public readonly int GenerateCount = generateCount;

	public readonly bool ShowRemainTime = showRemainTime;
}
