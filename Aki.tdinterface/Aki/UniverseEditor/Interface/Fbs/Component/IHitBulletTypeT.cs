namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitBulletTypeT
{
	public EHitBulletType Type { get; set; }

	public IHitBulletTypeT()
	{
		Type = EHitBulletType.OnlyDropAttack;
	}
}
