using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ClientConditionListenerComponent : IComponentBase
{
	private IClientConditionListenerComponent Instance;

	private List<IClientConditionListener> _ListenersCache;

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

	public virtual List<IClientConditionListener> Listeners
	{
		get
		{
			if (_ListenersInited)
			{
				return _ListenersCache;
			}
			_ListenersInited = true;
			int listenersLength = Instance.ListenersLength;
			_ListenersCache = new List<IClientConditionListener>(listenersLength);
			for (int i = 0; i < listenersLength; i++)
			{
				_ListenersCache.Add(IClientConditionListener.Create(Instance.Listeners(i)));
			}
			return _ListenersCache;
		}
	}

	public static ClientConditionListenerComponent Create(IClientConditionListenerComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientConditionListenerComponent
		{
			Instance = instance.Value
		};
	}
}
