using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneItemSeqEventCbType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemSeqEventCbType Instance;

	private ActionInfo? _ActionCache;

	private bool _ActionInited;

	public virtual ESceneItemSeqEventCbType Type => (ESceneItemSeqEventCbType)Instance.Type;

	public virtual string EventName => Instance.EventName;

	public virtual ActionInfo Action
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

	public static ISceneItemSeqEventCbType Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneItemSeqEventCbType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemSeqEventCbType
		{
			Instance = instance.Value
		};
	}
}
