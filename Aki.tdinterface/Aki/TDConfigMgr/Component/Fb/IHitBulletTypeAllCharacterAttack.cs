using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitBulletTypeAllCharacterAttack : IHitBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypeAllCharacterAttack Instance;

	public override EHitBulletType Type => (EHitBulletType)Instance.Type;

	public static IHitBulletTypeAllCharacterAttack Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypeAllCharacterAttack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitBulletTypeAllCharacterAttack
		{
			Instance = instance.Value
		};
	}
}
