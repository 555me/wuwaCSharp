using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public sealed class BoardSegment
{
	public readonly List<PieceClearEvent> Clears = new List<PieceClearEvent>();

	public readonly List<PieceHitEvent> Hits = new List<PieceHitEvent>();

	public readonly List<PieceMoveEvent> Moves = new List<PieceMoveEvent>();

	public bool IsEmpty
	{
		get
		{
			if (Clears.Count == 0 && Hits.Count == 0)
			{
				return Moves.Count == 0;
			}
			return false;
		}
	}

	public void Clear()
	{
		Clears.Clear();
		Hits.Clear();
		Moves.Clear();
	}
}
