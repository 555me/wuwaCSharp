using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitBulletTypeOnlyDropAttack : IHitBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypeOnlyDropAttack Instance;

	public override EHitBulletType Type => (EHitBulletType)Instance.Type;

	public static IHitBulletTypeOnlyDropAttack Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypeOnlyDropAttack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitBulletTypeOnlyDropAttack
		{
			Instance = instance.Value
		};
	}
}
