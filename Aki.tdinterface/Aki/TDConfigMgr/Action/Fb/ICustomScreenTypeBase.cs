using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomScreenTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenTypeBase Instance;

	public virtual ECustomScreenType Type => (ECustomScreenType)Instance.Type;

	public static ICustomScreenTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomScreenTypeBase
		{
			Instance = instance.Value
		};
	}
}
