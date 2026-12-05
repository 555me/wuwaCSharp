using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonBtActionContext : IActionContextType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtActionContext Instance;

	public new virtual string Type => Instance.Type;

	public static ICommonBtActionContext Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtActionContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonBtActionContext
		{
			Instance = instance.Value
		};
	}
}
