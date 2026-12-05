using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletType Instance;

	public virtual EHitBulletType Type => (EHitBulletType)Instance.Type;

	public static IHitBulletType Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitBulletType
		{
			Instance = instance.Value
		};
	}
}
