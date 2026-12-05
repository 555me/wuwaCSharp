using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventPianoSwitchPhase : IClientEventPianoEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventPianoSwitchPhase Instance;

	public override EClientEventPianoEventType Type => (EClientEventPianoEventType)Instance.Type;

	public static IClientEventPianoSwitchPhase Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventPianoSwitchPhase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventPianoSwitchPhase
		{
			Instance = instance.Value
		};
	}
}
