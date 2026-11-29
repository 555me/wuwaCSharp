using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TriggerUe5Component : IComponentBase
{
	private ITriggerUe5Component Instance;

	private ITriggerActions? _TriggerActionsCache;

	private bool _TriggerActionsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int MaxTriggerTimes => Instance.MaxTriggerTimes;

	public virtual bool IsNotLoad => Instance.IsNotLoad;

	public virtual ITriggerActions TriggerActions
	{
		get
		{
			if (_TriggerActionsInited)
			{
				return _TriggerActionsCache;
			}
			_TriggerActionsInited = true;
			_TriggerActionsCache = ITriggerActions.Create(Instance.TriggerActions);
			return _TriggerActionsCache;
		}
	}

	public static TriggerUe5Component Create(ITriggerUe5Component? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TriggerUe5Component
		{
			Instance = instance.Value
		};
	}
}
