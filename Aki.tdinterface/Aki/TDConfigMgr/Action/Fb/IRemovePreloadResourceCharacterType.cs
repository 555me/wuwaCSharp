using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemovePreloadResourceCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadResourceCharacterType Instance;

	public virtual ERemovePreloadResourceObjectType Type => (ERemovePreloadResourceObjectType)Instance.Type;

	public static IRemovePreloadResourceCharacterType Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadResourceCharacterType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemovePreloadResourceCharacterType
		{
			Instance = instance.Value
		};
	}
}
