using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;

public interface IMechanicContext
{
	IReadOnlyList<GridPosition> PickGenerateCells(int count, IReadOnlyList<CellZone> zones);

	int GetRecycleClearCount(EPieceType type);

	void TransformPiece(int envId, GridPosition pos, EPieceType type, int[]? extra = null);

	void ShowTip(string? textId, int remainingRounds, int generateCount);
}
