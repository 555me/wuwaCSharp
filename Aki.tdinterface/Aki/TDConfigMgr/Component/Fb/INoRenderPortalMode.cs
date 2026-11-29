using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INoRenderPortalMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INoRenderPortalMode Instance;

	public virtual ENoRenderPortalType Type => (ENoRenderPortalType)Instance.Type;

	public virtual EPortalModel PortalModel => (EPortalModel)Instance.PortalModel;

	public static INoRenderPortalMode Create(Aki.UniverseEditor.Interface.Fbs.Component.INoRenderPortalMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INoRenderPortalMode
		{
			Instance = instance.Value
		};
	}
}
