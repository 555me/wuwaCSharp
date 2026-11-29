using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreloadLinkResource : IPreloadCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreloadLinkResource Instance;

	public override EPreloadObjectType Type => (EPreloadObjectType)Instance.Type;

	public virtual int LinkResourceId => Instance.LinkResourceId;

	public static IPreloadLinkResource Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreloadLinkResource? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreloadLinkResource
		{
			Instance = instance.Value
		};
	}
}
