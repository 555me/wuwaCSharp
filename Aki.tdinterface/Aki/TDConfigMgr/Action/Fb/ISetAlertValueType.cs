using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetAlertValueType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetAlertValueType Instance;

	public virtual EValueChangeType Type => (EValueChangeType)Instance.Type;

	public static ISetAlertValueType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetAlertValueType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetAlertValueType
		{
			Instance = instance.Value
		};
	}
}
