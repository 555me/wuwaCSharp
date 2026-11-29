using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAlertValueSpeedChangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAlertValueSpeedChangeType Instance;

	public virtual EValueChangeType Type => (EValueChangeType)Instance.Type;

	public static IAlertValueSpeedChangeType Create(Aki.UniverseEditor.Interface.Fbs.Action.IAlertValueSpeedChangeType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAlertValueSpeedChangeType
		{
			Instance = instance.Value
		};
	}
}
