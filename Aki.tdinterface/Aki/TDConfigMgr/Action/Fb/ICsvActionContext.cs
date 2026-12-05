using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICsvActionContext : IActionContextType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICsvActionContext Instance;

	public new virtual string Type => Instance.Type;

	public static ICsvActionContext Create(Aki.UniverseEditor.Interface.Fbs.Action.ICsvActionContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICsvActionContext
		{
			Instance = instance.Value
		};
	}
}
