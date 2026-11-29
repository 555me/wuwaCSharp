using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICustomBulletLogic
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICustomBulletLogic Instance;

	public virtual ECustomBulletLogic Type => (ECustomBulletLogic)Instance.Type;

	public static ICustomBulletLogic Create(Aki.UniverseEditor.Interface.Fbs.Component.ICustomBulletLogic? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomBulletLogic
		{
			Instance = instance.Value
		};
	}
}
