using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SwitcherComponent : InteractiveComponent
{
	private ISwitcherComponent Instance;

	private List<ActionInfo> _OnActionsCache;

	private bool _OnActionsInited;

	private List<ActionInfo> _OffActionsCache;

	private bool _OffActionsInited;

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

	public override string Content => Instance.Content;

	public override string Icon => Instance.Icon;

	public override bool? EdIsLocked => null;

	public virtual List<ActionInfo> OnActions
	{
		get
		{
			if (_OnActionsInited)
			{
				return _OnActionsCache;
			}
			_OnActionsInited = true;
			int onActionsLength = Instance.OnActionsLength;
			_OnActionsCache = new List<ActionInfo>(onActionsLength);
			for (int i = 0; i < onActionsLength; i++)
			{
				_OnActionsCache.Add(ActionInfo.Create(Instance.OnActions(i)));
			}
			return _OnActionsCache;
		}
	}

	public virtual List<ActionInfo> OffActions
	{
		get
		{
			if (_OffActionsInited)
			{
				return _OffActionsCache;
			}
			_OffActionsInited = true;
			int offActionsLength = Instance.OffActionsLength;
			_OffActionsCache = new List<ActionInfo>(offActionsLength);
			for (int i = 0; i < offActionsLength; i++)
			{
				_OffActionsCache.Add(ActionInfo.Create(Instance.OffActions(i)));
			}
			return _OffActionsCache;
		}
	}

	public static SwitcherComponent Create(ISwitcherComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SwitcherComponent
		{
			Instance = instance.Value
		};
	}
}
