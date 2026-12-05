using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventTarget Instance;

	public virtual EClientEventTarget Type => (EClientEventTarget)Instance.Type;

	public static IClientEventTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventTarget
		{
			Instance = instance.Value
		};
	}
}
