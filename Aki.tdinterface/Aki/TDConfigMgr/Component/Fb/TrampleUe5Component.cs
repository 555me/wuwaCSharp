using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TrampleUe5Component : IComponentBase
{
	private ITrampleUe5Component Instance;

	private List<ActionInfo> _TriggerActionsCache;

	private bool _TriggerActionsInited;

	private List<ActionInfo> _RecoveryActionsCache;

	private bool _RecoveryActionsInited;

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

	public virtual bool IsDisposable => Instance.IsDisposable;

	public virtual List<ActionInfo> TriggerActions
	{
		get
		{
			if (_TriggerActionsInited)
			{
				return _TriggerActionsCache;
			}
			_TriggerActionsInited = true;
			int triggerActionsLength = Instance.TriggerActionsLength;
			_TriggerActionsCache = new List<ActionInfo>(triggerActionsLength);
			for (int i = 0; i < triggerActionsLength; i++)
			{
				_TriggerActionsCache.Add(ActionInfo.Create(Instance.TriggerActions(i)));
			}
			return _TriggerActionsCache;
		}
	}

	public virtual List<ActionInfo> RecoveryActions
	{
		get
		{
			if (_RecoveryActionsInited)
			{
				return _RecoveryActionsCache;
			}
			_RecoveryActionsInited = true;
			int recoveryActionsLength = Instance.RecoveryActionsLength;
			_RecoveryActionsCache = new List<ActionInfo>(recoveryActionsLength);
			for (int i = 0; i < recoveryActionsLength; i++)
			{
				_RecoveryActionsCache.Add(ActionInfo.Create(Instance.RecoveryActions(i)));
			}
			return _RecoveryActionsCache;
		}
	}

	public static TrampleUe5Component Create(ITrampleUe5Component? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TrampleUe5Component
		{
			Instance = instance.Value
		};
	}
}
