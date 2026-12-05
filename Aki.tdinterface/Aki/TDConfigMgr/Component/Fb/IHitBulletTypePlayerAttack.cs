using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitBulletTypePlayerAttack : IHitBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypePlayerAttack Instance;

	public override EHitBulletType Type => (EHitBulletType)Instance.Type;

	public static IHitBulletTypePlayerAttack Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypePlayerAttack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitBulletTypePlayerAttack
		{
			Instance = instance.Value
		};
	}
}
