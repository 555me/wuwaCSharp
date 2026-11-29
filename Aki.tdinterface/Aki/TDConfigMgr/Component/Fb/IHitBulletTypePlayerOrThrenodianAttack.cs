using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitBulletTypePlayerOrThrenodianAttack : IHitBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypePlayerOrThrenodianAttack Instance;

	public override EHitBulletType Type => (EHitBulletType)Instance.Type;

	public static IHitBulletTypePlayerOrThrenodianAttack Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypePlayerOrThrenodianAttack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitBulletTypePlayerOrThrenodianAttack
		{
			Instance = instance.Value
		};
	}
}
