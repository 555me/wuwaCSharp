using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAnsEvent : ISceneItemSeqEventCbType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAnsEvent Instance;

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

	public virtual float Duration => Instance.Duration;

	public static IAnsEvent Create(Aki.UniverseEditor.Interface.Fbs.Component.IAnsEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAnsEvent
		{
			Instance = instance.Value
		};
	}
}
