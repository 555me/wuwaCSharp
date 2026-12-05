using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventPianoUpdateSubtitle : IClientEventPianoEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventPianoUpdateSubtitle Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	public override EClientEventPianoEventType Type => (EClientEventPianoEventType)Instance.Type;

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = PlayFlow.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public virtual bool DisableMove => Instance.DisableMove;

	public static IClientEventPianoUpdateSubtitle Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventPianoUpdateSubtitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventPianoUpdateSubtitle
		{
			Instance = instance.Value
		};
	}
}
