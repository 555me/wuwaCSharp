using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFireBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFireBulletType Instance;

	public virtual EFireBulletType Type => (EFireBulletType)Instance.Type;

	public static IFireBulletType Create(Aki.UniverseEditor.Interface.Fbs.Action.IFireBulletType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFireBulletType
		{
			Instance = instance.Value
		};
	}
}
