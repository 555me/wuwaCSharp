using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public readonly record struct TetrisClearInfo
{
	public int[] ClearedRows { get; init; }

	public int[] ClearedCols { get; init; }

	public Dictionary<EGemType, int> CollectedGems { get; init; }

	public (int Row, int Column, int ColorId)[] ClearedPositions { get; init; }

	public (int Row, int Column, int ColorId)[] SealChangePositions { get; init; }

	public (int Row, int Column, int ColorId)[] Bombs { get; init; }

	public (int Row, int Column, int ColorId)[] SuperBombs { get; init; }

	public (int Row, int Column, int ColorId)[] TriggeredBombs { get; init; }

	public (int Row, int Column, int ColorId)[] TriggeredSuperBombs { get; init; }

	public int CumulateBombCount { get; init; }

	public bool IsBoardAllCleared { get; init; }

	public bool HasRemoveAnimation
	{
		get
		{
			if (ClearedPositions.Length == 0)
			{
				return SealChangePositions.Length != 0;
			}
			return true;
		}
	}

	public int Lines => ClearedRows.Length + ClearedCols.Length;

	public int BombCount => Bombs.Length + SuperBombs.Length;

	public bool IsBombExplosion => BombCount > 0;

	public int TriggeredBombCount => TriggeredBombs.Length + TriggeredSuperBombs.Length;

	public bool HasTriggeredBombs => TriggeredBombCount > 0;
}
