using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SendClientEvent : ActionParams
{
	private ISendClientEvent Instance;

	private Aki.TDConfigMgr.Action.IClientEventTarget _TargetCache;

	private bool _TargetInited;

	public virtual string EventName => Instance.EventName;

	public virtual Aki.TDConfigMgr.Action.IClientEventTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadSendClientEvent_Target(Instance);
			return _TargetCache;
		}
	}

	public static SendClientEvent Create(ISendClientEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SendClientEvent
		{
			Instance = instance.Value
		};
	}
}
