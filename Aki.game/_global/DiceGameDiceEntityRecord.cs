internal readonly struct DiceGameDiceEntityRecord
{
	internal long IncId { get; }

	internal bool IsPlayer1 { get; }

	internal int LocalIndex { get; }

	internal int GlobalIndex { get; }

	internal DiceGameDiceEntityRecord(long incId, bool isPlayer1, int localIndex, int globalIndex)
	{
		IncId = incId;
		IsPlayer1 = isPlayer1;
		LocalIndex = localIndex;
		GlobalIndex = globalIndex;
	}
}
