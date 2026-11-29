namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public sealed class ChargeGainComponent(int gainEnergy) : IPieceComponent, IClearBehavior
{
	public void OnCleared(IDispatchContext sink, Piece self, GridPosition pos, EPieceType? source)
	{
		if (gainEnergy > 0)
		{
			sink.AddCharge(gainEnergy);
			sink.EmitEnergyTrail(gainEnergy);
		}
	}
}
