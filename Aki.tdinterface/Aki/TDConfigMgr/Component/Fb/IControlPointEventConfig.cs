using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IControlPointEventConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IControlPointEventConfig Instance;

	private List<ActionInfo>? _LeftInEventActionsCache;

	private bool _LeftInEventActionsInited;

	private List<ActionInfo>? _LeftOutEventActionsCache;

	private bool _LeftOutEventActionsInited;

	private List<ActionInfo>? _RightInEventActionsCache;

	private bool _RightInEventActionsInited;

	private List<ActionInfo>? _RightOutEventActionsCache;

	private bool _RightOutEventActionsInited;

	public virtual int Index => Instance.Index;

	public virtual List<ActionInfo>? LeftInEventActions
	{
		get
		{
			if (_LeftInEventActionsInited)
			{
				return _LeftInEventActionsCache;
			}
			_LeftInEventActionsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int leftInEventActionsLength = Instance.LeftInEventActionsLength;
			_LeftInEventActionsCache = new List<ActionInfo>(leftInEventActionsLength);
			for (int i = 0; i < leftInEventActionsLength; i++)
			{
				_LeftInEventActionsCache.Add(ActionInfo.Create(Instance.LeftInEventActions(i)));
			}
			return _LeftInEventActionsCache;
		}
	}

	public virtual List<ActionInfo>? LeftOutEventActions
	{
		get
		{
			if (_LeftOutEventActionsInited)
			{
				return _LeftOutEventActionsCache;
			}
			_LeftOutEventActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int leftOutEventActionsLength = Instance.LeftOutEventActionsLength;
			_LeftOutEventActionsCache = new List<ActionInfo>(leftOutEventActionsLength);
			for (int i = 0; i < leftOutEventActionsLength; i++)
			{
				_LeftOutEventActionsCache.Add(ActionInfo.Create(Instance.LeftOutEventActions(i)));
			}
			return _LeftOutEventActionsCache;
		}
	}

	public virtual List<ActionInfo>? RightInEventActions
	{
		get
		{
			if (_RightInEventActionsInited)
			{
				return _RightInEventActionsCache;
			}
			_RightInEventActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int rightInEventActionsLength = Instance.RightInEventActionsLength;
			_RightInEventActionsCache = new List<ActionInfo>(rightInEventActionsLength);
			for (int i = 0; i < rightInEventActionsLength; i++)
			{
				_RightInEventActionsCache.Add(ActionInfo.Create(Instance.RightInEventActions(i)));
			}
			return _RightInEventActionsCache;
		}
	}

	public virtual List<ActionInfo>? RightOutEventActions
	{
		get
		{
			if (_RightOutEventActionsInited)
			{
				return _RightOutEventActionsCache;
			}
			_RightOutEventActionsInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int rightOutEventActionsLength = Instance.RightOutEventActionsLength;
			_RightOutEventActionsCache = new List<ActionInfo>(rightOutEventActionsLength);
			for (int i = 0; i < rightOutEventActionsLength; i++)
			{
				_RightOutEventActionsCache.Add(ActionInfo.Create(Instance.RightOutEventActions(i)));
			}
			return _RightOutEventActionsCache;
		}
	}

	public static IControlPointEventConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IControlPointEventConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IControlPointEventConfig
		{
			Instance = instance.Value
		};
	}
}
