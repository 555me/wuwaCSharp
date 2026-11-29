namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOnThrowTriggerTimeConditionT
{
	public EBulletCreateCondition Type { get; set; }

	public long BulletId { get; set; }

	public float TriggerTime { get; set; }

	public IOnThrowTriggerTimeConditionT()
	{
		Type = EBulletCreateCondition.OnHit;
		BulletId = 0L;
		TriggerTime = 0f;
	}
}
