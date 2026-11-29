namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

internal class PressureTriggerRollbackCapture(WuWaGoPressureTriggerEntity entity) : GameplayEntityRollbackCapture<WuWaGoPressureTriggerEntity>(entity)
{
	private readonly int OccupantId = entity.CurrentOccupantId;

	private readonly bool IsDirty = entity.Dirty;

	public override void Restore()
	{
		base.Restore();
		Entity.RestoreOccupantStateForRollback(OccupantId, IsDirty);
		Entity.SyncPresentationForRollback();
	}
}
