namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitBulletTypeAllCharacterAttackT
{
	public EHitBulletType Type { get; set; }

	public IHitBulletTypeAllCharacterAttackT()
	{
		Type = EHitBulletType.OnlyDropAttack;
	}
}
