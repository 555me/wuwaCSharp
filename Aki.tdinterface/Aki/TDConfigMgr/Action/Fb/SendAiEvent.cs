using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SendAiEvent : ActionParams
{
	private ISendAiEvent Instance;

	public virtual int? EntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EntityId;
		}
	}

	public virtual EAiEventType EventType => (EAiEventType)Instance.EventType;

	public static SendAiEvent Create(ISendAiEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SendAiEvent
		{
			Instance = instance.Value
		};
	}
}
