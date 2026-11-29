using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IScreenType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IScreenType Instance;

	public virtual EScreenType Type => (EScreenType)Instance.Type;

	public static IScreenType Create(Aki.UniverseEditor.Interface.Fbs.Action.IScreenType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IScreenType
		{
			Instance = instance.Value
		};
	}
}
