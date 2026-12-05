namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOnOpenGravityCollisionConditionT
{
	public EBulletCreateCondition Type { get; set; }

	public long BulletId { get; set; }

	public IOnOpenGravityCollisionConditionT()
	{
		Type = EBulletCreateCondition.OnHit;
		BulletId = 0L;
	}
}
