namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsSettlementSnapshot
{
	public required DartsFinishPayload Result { get; init; }

	public required DartsStatsSnapshot Stats { get; init; }

	public required DartsSettlementRewardResult Reward { get; init; }
}
