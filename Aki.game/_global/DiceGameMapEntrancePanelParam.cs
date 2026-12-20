using System;

internal sealed class DiceGameMapEntrancePanelParam
{
	public int ActivityId { get; init; }

	public int NpcId { get; init; }

	public EDiceGameMapOpenSource Source { get; init; }

	public Nullable ChallengeType { get; init; }
}
