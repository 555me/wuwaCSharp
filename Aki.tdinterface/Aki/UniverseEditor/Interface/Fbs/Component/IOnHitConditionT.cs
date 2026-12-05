namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOnHitConditionT
{
	public EBulletCreateCondition Type { get; set; }

	public long BulletId { get; set; }

	public IOnHitConditionT()
	{
		Type = EBulletCreateCondition.OnHit;
		BulletId = 0L;
	}
}
