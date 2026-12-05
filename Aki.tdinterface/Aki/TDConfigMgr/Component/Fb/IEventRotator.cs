using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEventRotator
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEventRotator Instance;

	private List<ActionInfo> _StartActionsCache;

	private bool _StartActionsInited;

	private List<ActionInfo> _EndActionsCache;

	private bool _EndActionsInited;

	public virtual List<ActionInfo> StartActions
	{
		get
		{
			if (_StartActionsInited)
			{
				return _StartActionsCache;
			}
			_StartActionsInited = true;
			int startActionsLength = Instance.StartActionsLength;
			_StartActionsCache = new List<ActionInfo>(startActionsLength);
			for (int i = 0; i < startActionsLength; i++)
			{
				_StartActionsCache.Add(ActionInfo.Create(Instance.StartActions(i)));
			}
			return _StartActionsCache;
		}
	}

	public virtual List<ActionInfo> EndActions
	{
		get
		{
			if (_EndActionsInited)
			{
				return _EndActionsCache;
			}
			_EndActionsInited = true;
			int endActionsLength = Instance.EndActionsLength;
			_EndActionsCache = new List<ActionInfo>(endActionsLength);
			for (int i = 0; i < endActionsLength; i++)
			{
				_EndActionsCache.Add(ActionInfo.Create(Instance.EndActions(i)));
			}
			return _EndActionsCache;
		}
	}

	public static IEventRotator Create(Aki.UniverseEditor.Interface.Fbs.Component.IEventRotator? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEventRotator
		{
			Instance = instance.Value
		};
	}
}
