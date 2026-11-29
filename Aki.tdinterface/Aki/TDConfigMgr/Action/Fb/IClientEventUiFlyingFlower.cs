using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventUiFlyingFlower : IClientEventUi
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventUiFlyingFlower Instance;

	private IClientEventFlyingFlowerUpdateSubtitle? _EventTypeCache;

	private bool _EventTypeInited;

	public override EClientEventUiType Type => (EClientEventUiType)Instance.Type;

	public virtual IClientEventFlyingFlowerUpdateSubtitle EventType
	{
		get
		{
			if (_EventTypeInited)
			{
				return _EventTypeCache;
			}
			_EventTypeInited = true;
			_EventTypeCache = IClientEventFlyingFlowerUpdateSubtitle.Create(Instance.EventType);
			return _EventTypeCache;
		}
	}

	public static IClientEventUiFlyingFlower Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventUiFlyingFlower? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventUiFlyingFlower
		{
			Instance = instance.Value
		};
	}
}
