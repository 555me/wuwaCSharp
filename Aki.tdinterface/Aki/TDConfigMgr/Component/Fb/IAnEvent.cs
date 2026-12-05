using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAnEvent : ISceneItemSeqEventCbType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAnEvent Instance;

	private ActionInfo? _ActionCache;

	private bool _ActionInited;

	public override ESceneItemSeqEventCbType Type => (ESceneItemSeqEventCbType)Instance.Type;

	public override string EventName => Instance.EventName;

	public override ActionInfo Action
	{
		get
		{
			if (_ActionInited)
			{
				return _ActionCache;
			}
			_ActionInited = true;
			_ActionCache = ActionInfo.Create(Instance.Action);
			return _ActionCache;
		}
	}

	public static IAnEvent Create(Aki.UniverseEditor.Interface.Fbs.Component.IAnEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAnEvent
		{
			Instance = instance.Value
		};
	}
}
