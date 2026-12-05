using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICreateBulletConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICreateBulletConfig Instance;

	public virtual long BulletId => Instance.BulletId;

	public virtual float Delay => Instance.Delay;

	public static ICreateBulletConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICreateBulletConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICreateBulletConfig
		{
			Instance = instance.Value
		};
	}
}
