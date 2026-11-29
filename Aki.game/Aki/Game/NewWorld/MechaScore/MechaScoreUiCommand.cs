namespace Aki.Game.NewWorld.MechaScore;

public sealed class MechaScoreUiCommand
{
	public int GroupId;

	public MechaScorePerformData? PerformData;

	public int ScoreId;

	public required EMechaScoreUiCommandType Type;
}
