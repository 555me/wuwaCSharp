using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class ResultKeeper : ISolvedSequencesConsumer
{
	private readonly Dictionary<EPieceType, int> ClearedCounts = new Dictionary<EPieceType, int>();

	public int Score { get; private set; }

	public int ClearedCountOf(EPieceType type)
	{
		return ClearedCounts.GetValueOrDefault(type, 0);
	}

	public void OnSequencesSolved(SolvedData solved)
	{
		Score += solved.SegmentScore;
		List<EPieceType> clearedThisSegment = solved.ClearedThisSegment;
		for (int i = 0; i < clearedThisSegment.Count; i++)
		{
			ClearedCounts[clearedThisSegment[i]] = ClearedCounts.GetValueOrDefault(clearedThisSegment[i], 0) + 1;
		}
	}

	public void Reset()
	{
		Score = 0;
		ClearedCounts.Clear();
	}
}
