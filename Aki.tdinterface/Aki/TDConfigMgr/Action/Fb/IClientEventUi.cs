using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventUi
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventUi Instance;

	public virtual EClientEventUiType Type => (EClientEventUiType)Instance.Type;

	public static IClientEventUi Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventUi
		{
			Instance = instance.Value
		};
	}
}
