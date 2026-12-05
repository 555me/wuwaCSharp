namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class ChainComponent(int durability) : IPieceComponent
{
	public EPieceCaps Caps => EPieceCaps.Block | EPieceCaps.Chain;

	public void OnAttach(ref PieceComponentState state)
	{
		state.Val1 = durability;
	}
}
