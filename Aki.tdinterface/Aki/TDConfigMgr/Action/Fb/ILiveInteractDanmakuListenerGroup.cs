using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveInteractDanmakuListenerGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuListenerGroup Instance;

	private Aki.TDConfigMgr.Action.ILiveInteractDanmakuTrigger _TriggerCache;

	private bool _TriggerInited;

	public virtual Aki.TDConfigMgr.Action.ILiveInteractDanmakuTrigger Trigger
	{
		get
		{
			if (_TriggerInited)
			{
				return _TriggerCache;
			}
			_TriggerInited = true;
			_TriggerCache = ActionReadHelper.ReadILiveInteractDanmakuListenerGroup_Trigger(Instance);
			return _TriggerCache;
		}
	}

	public virtual int DanmakuPoolId => Instance.DanmakuPoolId;

	public virtual int TriggerCount => Instance.TriggerCount;

	public virtual int MaxTriggerCount => Instance.MaxTriggerCount;

	public static ILiveInteractDanmakuListenerGroup Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuListenerGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveInteractDanmakuListenerGroup
		{
			Instance = instance.Value
		};
	}
}
