namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBulletCreateConditionT
{
	public EBulletCreateCondition Type { get; set; }

	public long BulletId { get; set; }

	public IBulletCreateConditionT()
	{
		Type = EBulletCreateCondition.OnHit;
		BulletId = 0L;
	}
}
