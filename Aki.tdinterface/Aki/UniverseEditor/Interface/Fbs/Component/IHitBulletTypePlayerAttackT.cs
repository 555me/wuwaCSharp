namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitBulletTypePlayerAttackT
{
	public EHitBulletType Type { get; set; }

	public IHitBulletTypePlayerAttackT()
	{
		Type = EHitBulletType.OnlyDropAttack;
	}
}
