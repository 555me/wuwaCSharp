namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public interface ISwapEffectBehavior
{
	bool CanSwapWith(Piece other);

	void OnSwapped(IDispatchContext sink, Piece self, GridPosition selfPos, Piece other, GridPosition otherPos);
}
