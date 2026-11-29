namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class LandRemoveComponent : IPieceComponent, ILandBehavior
{
	public EPieceCaps Caps => EPieceCaps.Land;

	public void OnLandedBottom(IDispatchContext sink, Piece self, GridPosition pos)
	{
		sink.RemovePiece(pos);
	}
}
