using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventPianoEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventPianoEvent Instance;

	public virtual EClientEventPianoEventType Type => (EClientEventPianoEventType)Instance.Type;

	public static IClientEventPianoEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventPianoEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventPianoEvent
		{
			Instance = instance.Value
		};
	}
}
