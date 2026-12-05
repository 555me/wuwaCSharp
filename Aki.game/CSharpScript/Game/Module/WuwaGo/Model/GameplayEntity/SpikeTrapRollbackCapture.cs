namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class SpikeTrapRollbackCapture(WuWaGoSpikeTrapEntity entity) : GameplayEntityRollbackCapture<WuWaGoSpikeTrapEntity>(entity)
{
	private readonly int StepCount = entity.CurrentStepCount;

	private readonly int OccupantId = entity.PeekOccupantId();

	private readonly int PrevOccupantId = entity.PeekPrevOccupantId();

	private readonly bool IsDirty = entity.PeekIsDirty();

	public override void Restore()
	{
		base.Restore();
		Entity.RestoreOccupantTrackingForRollback(StepCount, OccupantId, PrevOccupantId, IsDirty);
	}
}
