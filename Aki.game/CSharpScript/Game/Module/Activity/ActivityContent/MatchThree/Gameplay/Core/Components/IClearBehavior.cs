namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public interface IClearBehavior
{
	void OnCleared(IDispatchContext sink, Piece self, GridPosition pos, EPieceType? source);
}
