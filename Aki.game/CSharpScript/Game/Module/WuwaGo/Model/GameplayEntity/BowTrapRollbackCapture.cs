namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class BowTrapRollbackCapture(WuWaGoBowTrapEntity entity) : GameplayEntityRollbackCapture<WuWaGoBowTrapEntity>(entity)
{
	private readonly int LastShootRound = entity.PeekLastShootRound();

	public override void Restore()
	{
		base.Restore();
		Entity.MarkShotInRound(LastShootRound);
	}
}
