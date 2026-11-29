using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventUiPlayPiano : IClientEventUi
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventUiPlayPiano Instance;

	private Aki.TDConfigMgr.Action.IClientEventPianoEvent _EventTypeCache;

	private bool _EventTypeInited;

	public override EClientEventUiType Type => (EClientEventUiType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.IClientEventPianoEvent EventType
	{
		get
		{
			if (_EventTypeInited)
			{
				return _EventTypeCache;
			}
			_EventTypeInited = true;
			_EventTypeCache = ActionReadHelper.ReadIClientEventUiPlayPiano_EventType(Instance);
			return _EventTypeCache;
		}
	}

	public static IClientEventUiPlayPiano Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventUiPlayPiano? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventUiPlayPiano
		{
			Instance = instance.Value
		};
	}
}
