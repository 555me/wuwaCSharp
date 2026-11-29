using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGmActionContext : IActionContextType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGmActionContext Instance;

	public new virtual string Type => Instance.Type;

	public static IGmActionContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IGmActionContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGmActionContext
		{
			Instance = instance.Value
		};
	}
}
