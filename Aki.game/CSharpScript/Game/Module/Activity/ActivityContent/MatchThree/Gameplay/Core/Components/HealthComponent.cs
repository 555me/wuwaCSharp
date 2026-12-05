namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class HealthComponent(int count) : IPieceComponent
{
	public EPieceCaps Caps => EPieceCaps.Health;

	public void OnAttach(ref PieceComponentState state)
	{
		state.Val1 = count;
	}
}
