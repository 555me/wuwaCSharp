using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SceneItemEventListenerComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SceneItemEventListenerComponent? FbInstance;

	protected new SceneItemEventListenerComponent_SetValue? PocoInterface;

	private List<ISceneItemEventConfig> _EventsCache;

	private bool _EventsInited;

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

	public virtual List<ISceneItemEventConfig> Events
	{
		get
		{
			if (_EventsInited)
			{
				return _EventsCache;
			}
			_EventsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ISceneItemEventConfig> events = FbInstance.Events;
				if (events != null)
				{
					_EventsCache = new List<ISceneItemEventConfig>(events.Count);
					for (int i = 0; i < events.Count; i++)
					{
						_EventsCache.Add(ISceneItemEventConfig.Create(events[i]));
					}
				}
			}
			else
			{
				_EventsCache = PocoInterface?.Events;
			}
			return _EventsCache;
		}
		set
		{
			GetOrCreatePoco().Events = value;
			_EventsInited = false;
		}
	}

	private SceneItemEventListenerComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SceneItemEventListenerComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SceneItemEventListenerComponent_SetValue());
	}

	public static SceneItemEventListenerComponent Create(Aki.TDConfigMgr.Component.Fb.SceneItemEventListenerComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SceneItemEventListenerComponent
		{
			FbInstance = instance
		};
	}

	public static SceneItemEventListenerComponent CreateFromSetValue(SceneItemEventListenerComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SceneItemEventListenerComponent
		{
			PocoInterface = value
		};
	}

	public new SceneItemEventListenerComponent_SetValue ToSetValue()
	{
		return new SceneItemEventListenerComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Events = Events
		};
	}
}
