namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class TurnGainComponent(int gainTurns) : IClearBehavior, IPieceComponent
{
	public void OnCleared(IDispatchContext sink, Piece self, GridPosition pos, EPieceType? source)
	{
		if (gainTurns > 0)
		{
			sink.AddTurns(gainTurns);
		}
	}
}
