namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOnMatchingConditionT
{
	public EBulletCreateCondition Type { get; set; }

	public long BulletId { get; set; }

	public IOnMatchingConditionT()
	{
		Type = EBulletCreateCondition.OnHit;
		BulletId = 0L;
	}
}
