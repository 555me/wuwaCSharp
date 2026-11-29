namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class MatchableComponent : IPieceComponent, IClearBehavior
{
	public EPieceCaps Caps => EPieceCaps.Matchable;

	public void OnCleared(IDispatchContext sink, Piece self, GridPosition pos, EPieceType? source)
	{
		EliminateRule currentClearRule = sink.CurrentClearRule;
		if (currentClearRule != null)
		{
			sink.AddScore(currentClearRule.PieceScore);
			Charge(sink, currentClearRule.PieceEnergy);
			return;
		}
		var (energy, amount) = sink.Board.GetPieceGain(self.Type);
		sink.AddScore(amount);
		Charge(sink, energy);
	}

	private static void Charge(IDispatchContext sink, int energy)
	{
		sink.AddCharge(energy);
		if (energy > 0)
		{
			sink.EmitEnergyTrail(energy);
		}
	}
}
