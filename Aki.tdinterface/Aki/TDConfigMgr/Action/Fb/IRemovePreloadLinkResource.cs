using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemovePreloadLinkResource : IRemovePreloadResourceCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadLinkResource Instance;

	public override ERemovePreloadResourceObjectType Type => (ERemovePreloadResourceObjectType)Instance.Type;

	public virtual int LinkResourceId => Instance.LinkResourceId;

	public static IRemovePreloadLinkResource Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadLinkResource? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemovePreloadLinkResource
		{
			Instance = instance.Value
		};
	}
}
