using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreloadCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreloadCharacterType Instance;

	public virtual EPreloadObjectType Type => (EPreloadObjectType)Instance.Type;

	public static IPreloadCharacterType Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreloadCharacterType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreloadCharacterType
		{
			Instance = instance.Value
		};
	}
}
