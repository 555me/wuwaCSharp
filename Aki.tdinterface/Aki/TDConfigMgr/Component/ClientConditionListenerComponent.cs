using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ClientConditionListenerComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ClientConditionListenerComponent? FbInstance;

	protected new ClientConditionListenerComponent_SetValue? PocoInterface;

	private List<IClientConditionListener> _ListenersCache;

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

	public virtual List<IClientConditionListener> Listeners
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
				List<Aki.TDConfigMgr.Component.Fb.IClientConditionListener> listeners = FbInstance.Listeners;
				if (listeners != null)
				{
					_ListenersCache = new List<IClientConditionListener>(listeners.Count);
					for (int i = 0; i < listeners.Count; i++)
					{
						_ListenersCache.Add(IClientConditionListener.Create(listeners[i]));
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

	private ClientConditionListenerComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClientConditionListenerComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClientConditionListenerComponent_SetValue());
	}

	public static ClientConditionListenerComponent Create(Aki.TDConfigMgr.Component.Fb.ClientConditionListenerComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClientConditionListenerComponent
		{
			FbInstance = instance
		};
	}

	public static ClientConditionListenerComponent CreateFromSetValue(ClientConditionListenerComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClientConditionListenerComponent
		{
			PocoInterface = value
		};
	}

	public new ClientConditionListenerComponent_SetValue ToSetValue()
	{
		return new ClientConditionListenerComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Listeners = Listeners
		};
	}
}
