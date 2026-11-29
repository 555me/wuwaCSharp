namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public interface ILandBehavior
{
	void OnLandedBottom(IDispatchContext sink, Piece self, GridPosition pos);
}
