using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerInitiator : INpcGroupPerformInitiatorType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerInitiator Instance;

	public override ENpcGroupPerformInitiatorType Type => (ENpcGroupPerformInitiatorType)Instance.Type;

	public static IPlayerInitiator Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerInitiator? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerInitiator
		{
			Instance = instance.Value
		};
	}
}
