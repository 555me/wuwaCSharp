using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcGroupPerformInitiatorType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupPerformInitiatorType Instance;

	public virtual ENpcGroupPerformInitiatorType Type => (ENpcGroupPerformInitiatorType)Instance.Type;

	public static INpcGroupPerformInitiatorType Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupPerformInitiatorType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcGroupPerformInitiatorType
		{
			Instance = instance.Value
		};
	}
}
