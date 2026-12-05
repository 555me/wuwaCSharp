using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMinAlertValue : ISetAlertValueType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMinAlertValue Instance;

	public override EValueChangeType Type => (EValueChangeType)Instance.Type;

	public static IMinAlertValue Create(Aki.UniverseEditor.Interface.Fbs.Action.IMinAlertValue? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMinAlertValue
		{
			Instance = instance.Value
		};
	}
}
