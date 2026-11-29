namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class BombComponent(int rows, int cols) : IPieceComponent, IClearBehavior
{
	public void OnCleared(IDispatchContext sink, Piece self, GridPosition pos, EPieceType? source)
	{
		int num = rows / 2;
		int num2 = cols / 2;
		sink.MarkDetonationPresentation(pos);
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num2; j <= num2; j++)
			{
				if (i != 0 || j != 0)
				{
					sink.RequestClear(new GridPosition(pos.Row + i, pos.Col + j), 0, EPieceClearReason.SplashedByBomb, pos);
				}
			}
		}
	}
}
