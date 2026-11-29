using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneItemEventConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ISceneItemEventConfig? FbInstance;

	protected ISceneItemEventConfig_SetValue? PocoInterface;

	private List<ISceneItemSequenceEventData>? _SequenceEventsCache;

	private bool _SequenceEventsInited;

	public virtual string EntityStateTagName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityStateTagName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EntityStateTagName;
		}
		set
		{
			GetOrCreatePoco().EntityStateTagName = value;
		}
	}

	public virtual List<ISceneItemSequenceEventData>? SequenceEvents
	{
		get
		{
			if (_SequenceEventsInited)
			{
				return _SequenceEventsCache;
			}
			_SequenceEventsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ISceneItemSequenceEventData> sequenceEvents = FbInstance.SequenceEvents;
				if (sequenceEvents != null)
				{
					_SequenceEventsCache = new List<ISceneItemSequenceEventData>(sequenceEvents.Count);
					for (int i = 0; i < sequenceEvents.Count; i++)
					{
						_SequenceEventsCache.Add(ISceneItemSequenceEventData.Create(sequenceEvents[i]));
					}
				}
			}
			else
			{
				_SequenceEventsCache = PocoInterface?.SequenceEvents;
			}
			return _SequenceEventsCache;
		}
		set
		{
			GetOrCreatePoco().SequenceEvents = value;
			_SequenceEventsInited = false;
		}
	}

	private ISceneItemEventConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemEventConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemEventConfig_SetValue());
	}

	public static ISceneItemEventConfig Create(Aki.TDConfigMgr.Component.Fb.ISceneItemEventConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemEventConfig
		{
			FbInstance = instance
		};
	}

	public static ISceneItemEventConfig CreateFromSetValue(ISceneItemEventConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemEventConfig
		{
			PocoInterface = value
		};
	}

	public ISceneItemEventConfig_SetValue ToSetValue()
	{
		return new ISceneItemEventConfig_SetValue
		{
			EntityStateTagName = EntityStateTagName,
			SequenceEvents = SequenceEvents
		};
	}
}
