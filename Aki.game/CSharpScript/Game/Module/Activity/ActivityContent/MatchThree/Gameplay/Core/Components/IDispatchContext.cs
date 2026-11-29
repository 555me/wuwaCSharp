namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public interface IDispatchContext
{
	Board Board { get; }

	EliminateRule? CurrentClearRule { get; }

	void RequestClear(GridPosition pos, int delayMs = 0, EPieceClearReason reason = EPieceClearReason.Matched, GridPosition? detonationSource = null);

	void MarkDetonationPresentation(GridPosition pos);

	void MarkCrossClearPresentation(GridPosition pos);

	void RequestUltimateStrike(GridPosition origin, GridPosition target, EPieceClearReason reason);

	void RemovePiece(GridPosition pos);

	int NextRandom(int maxExclusive);

	void AddScore(int amount);

	void AddCharge(int amount);

	void AddTurns(int amount);

	void EmitEnergyTrail(int energy);
}
