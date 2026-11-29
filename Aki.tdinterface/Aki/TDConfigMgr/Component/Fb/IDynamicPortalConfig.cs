using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicPortalConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicPortalConfig Instance;

	public virtual EPortalModel PortalModel => (EPortalModel)Instance.PortalModel;

	public virtual string TemplateId => Instance.TemplateId;

	public static IDynamicPortalConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicPortalConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicPortalConfig
		{
			Instance = instance.Value
		};
	}
}
