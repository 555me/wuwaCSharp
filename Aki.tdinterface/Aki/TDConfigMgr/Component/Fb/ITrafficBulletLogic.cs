using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITrafficBulletLogic : ICustomBulletLogic
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITrafficBulletLogic Instance;

	public override ECustomBulletLogic Type => (ECustomBulletLogic)Instance.Type;

	public virtual float MinSpeed => Instance.MinSpeed;

	public static ITrafficBulletLogic Create(Aki.UniverseEditor.Interface.Fbs.Component.ITrafficBulletLogic? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrafficBulletLogic
		{
			Instance = instance.Value
		};
	}
}
