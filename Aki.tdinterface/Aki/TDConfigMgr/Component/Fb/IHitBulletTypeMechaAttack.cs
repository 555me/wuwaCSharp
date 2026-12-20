using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitBulletTypeMechaAttack : IHitBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypeMechaAttack Instance;

	public override EHitBulletType Type => (EHitBulletType)Instance.Type;

	public static IHitBulletTypeMechaAttack Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypeMechaAttack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitBulletTypeMechaAttack
		{
			Instance = instance.Value
		};
	}
}
