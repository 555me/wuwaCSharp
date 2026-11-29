namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

internal class PullRodRollbackCapture : GameplayEntityRollbackCapture<WuWaGoPullRodEntity>
{
	public PullRodRollbackCapture(WuWaGoPullRodEntity entity)
		: base(entity)
	{
	}

	public override void Restore()
	{
		base.Restore();
		Entity.SyncPresentationForRollback();
	}
}
