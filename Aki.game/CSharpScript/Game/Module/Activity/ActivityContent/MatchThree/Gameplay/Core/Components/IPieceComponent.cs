namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public interface IPieceComponent
{
	EPieceCaps Caps => EPieceCaps.None;

	void OnAttach(ref PieceComponentState state)
	{
	}
}
