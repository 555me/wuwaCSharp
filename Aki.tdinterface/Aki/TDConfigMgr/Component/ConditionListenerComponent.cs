using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ConditionListenerComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ConditionListenerComponent? FbInstance;

	protected new ConditionListenerComponent_SetValue? PocoInterface;

	private List<ICondtionListener> _ListenersCache;

	private bool _ListenersInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual List<ICondtionListener> Listeners
	{
		get
		{
			if (_ListenersInited)
			{
				return _ListenersCache;
			}
			_ListenersInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ICondtionListener> listeners = FbInstance.Listeners;
				if (listeners != null)
				{
					_ListenersCache = new List<ICondtionListener>(listeners.Count);
					for (int i = 0; i < listeners.Count; i++)
					{
						_ListenersCache.Add(ICondtionListener.Create(listeners[i]));
					}
				}
			}
			else
			{
				_ListenersCache = PocoInterface?.Listeners;
			}
			return _ListenersCache;
		}
		set
		{
			GetOrCreatePoco().Listeners = value;
			_ListenersInited = false;
		}
	}

	private ConditionListenerComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ConditionListenerComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ConditionListenerComponent_SetValue());
	}

	public static ConditionListenerComponent Create(Aki.TDConfigMgr.Component.Fb.ConditionListenerComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ConditionListenerComponent
		{
			FbInstance = instance
		};
	}

	public static ConditionListenerComponent CreateFromSetValue(ConditionListenerComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ConditionListenerComponent
		{
			PocoInterface = value
		};
	}

	public new ConditionListenerComponent_SetValue ToSetValue()
	{
		return new ConditionListenerComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Listeners = Listeners
		};
	}
}
