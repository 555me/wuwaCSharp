using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class CrossClearComponent : IPieceComponent, IClearBehavior
{
	public void OnCleared(IDispatchContext sink, Piece self, GridPosition pos, EPieceType? source)
	{
		sink.MarkCrossClearPresentation(pos);
		sink.MarkDetonationPresentation(pos);
		for (int i = 0; i < 8; i++)
		{
			sink.RequestClear(new GridPosition(pos.Row, i), Math.Abs(i - pos.Col) * 55, EPieceClearReason.SplashedByCross, pos);
		}
		for (int j = 0; j < 7; j++)
		{
			sink.RequestClear(new GridPosition(j, pos.Col), Math.Abs(j - pos.Row) * 55, EPieceClearReason.SplashedByCross, pos);
		}
	}
}
