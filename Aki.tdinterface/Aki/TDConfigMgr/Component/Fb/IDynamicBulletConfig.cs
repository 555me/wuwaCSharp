using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicBulletConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicBulletConfig Instance;

	public virtual int BulletId => Instance.BulletId;

	public virtual EPortalModel PortalModel => (EPortalModel)Instance.PortalModel;

	public virtual string TemplateId => Instance.TemplateId;

	public static IDynamicBulletConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicBulletConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicBulletConfig
		{
			Instance = instance.Value
		};
	}
}
