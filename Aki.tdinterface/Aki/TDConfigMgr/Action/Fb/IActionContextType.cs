using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActionContextType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActionContextType Instance;

	public virtual TActionContextType Type => (TActionContextType)Instance.Type;

	public static IActionContextType Create(Aki.UniverseEditor.Interface.Fbs.Action.IActionContextType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActionContextType
		{
			Instance = instance.Value
		};
	}
}
