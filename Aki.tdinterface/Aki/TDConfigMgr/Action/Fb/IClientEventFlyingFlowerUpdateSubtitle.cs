using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventFlyingFlowerUpdateSubtitle : IClientEventFlyingFlowerEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventFlyingFlowerUpdateSubtitle Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	public override EClientEventFlyingFlowerEventType Type => (EClientEventFlyingFlowerEventType)Instance.Type;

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

	public static IClientEventFlyingFlowerUpdateSubtitle Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventFlyingFlowerUpdateSubtitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventFlyingFlowerUpdateSubtitle
		{
			Instance = instance.Value
		};
	}
}
