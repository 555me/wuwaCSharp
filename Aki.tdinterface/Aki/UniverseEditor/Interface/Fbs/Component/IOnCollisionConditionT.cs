namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOnCollisionConditionT
{
	public EBulletCreateCondition Type { get; set; }

	public long BulletId { get; set; }

	public ITriggerCountConfigT TriggerCount { get; set; }

	public IOnCollisionConditionT()
	{
		Type = EBulletCreateCondition.OnHit;
		BulletId = 0L;
		TriggerCount = null;
	}
}
