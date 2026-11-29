using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ConditionListenerComponent : IComponentBase
{
	private IConditionListenerComponent Instance;

	private List<ICondtionListener> _ListenersCache;

	private bool _ListenersInited;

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

	public virtual List<ICondtionListener> Listeners
	{
		get
		{
			if (_ListenersInited)
			{
				return _ListenersCache;
			}
			_ListenersInited = true;
			int listenersLength = Instance.ListenersLength;
			_ListenersCache = new List<ICondtionListener>(listenersLength);
			for (int i = 0; i < listenersLength; i++)
			{
				_ListenersCache.Add(ICondtionListener.Create(Instance.Listeners(i)));
			}
			return _ListenersCache;
		}
	}

	public static ConditionListenerComponent Create(IConditionListenerComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ConditionListenerComponent
		{
			Instance = instance.Value
		};
	}
}
