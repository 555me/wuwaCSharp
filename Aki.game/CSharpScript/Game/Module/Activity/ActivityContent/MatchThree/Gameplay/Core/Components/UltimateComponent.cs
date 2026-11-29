namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class UltimateComponent : IPieceComponent, ISwapEffectBehavior, IClearBehavior
{
	public EPieceCaps Caps => EPieceCaps.SwapEffect;

	public bool CanSwapWith(Piece other)
	{
		if (other.Type != EPieceType.Ultimate)
		{
			return MatchThreeGameplayDefine.NormalPieceTypes.Contains(other.Type);
		}
		return true;
	}

	public void OnSwapped(IDispatchContext sink, Piece self, GridPosition selfPos, Piece other, GridPosition otherPos)
	{
		if (other.Type == EPieceType.Ultimate)
		{
			sink.RequestClear(selfPos, 0, EPieceClearReason.UltimateAllManual);
			sink.RequestClear(otherPos, 0, EPieceClearReason.UltimateAllPassive);
			for (int i = 0; i < 7; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					Piece? piece = sink.Board.GetPiece(i, j);
					if (piece == null || piece.Type != EPieceType.Ultimate)
					{
						sink.RequestClear(new GridPosition(i, j), 0, EPieceClearReason.ClearSelf);
					}
				}
			}
		}
		else
		{
			sink.RequestClear(selfPos, 0, EPieceClearReason.ClearSelf);
			ClearAllOfType(sink, other.Type, selfPos);
		}
	}

	public void OnCleared(IDispatchContext sink, Piece self, GridPosition pos, EPieceType? source)
	{
		if (source.HasValue)
		{
			ClearAllOfType(sink, source.Value, pos);
		}
	}

	private static void ClearAllOfType(IDispatchContext sink, EPieceType targetType, GridPosition origin)
	{
		Board board = sink.Board;
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Piece piece = board.GetPiece(i, j);
				if (piece != null && piece.Type == targetType)
				{
					sink.RequestUltimateStrike(origin, new GridPosition(i, j), EPieceClearReason.ClearSelf);
				}
			}
		}
	}
}
