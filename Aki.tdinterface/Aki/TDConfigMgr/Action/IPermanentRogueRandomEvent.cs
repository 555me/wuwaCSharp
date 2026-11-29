using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPermanentRogueRandomEvent : ISystemOptionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPermanentRogueRandomEvent? FbInstance;

	protected new IPermanentRogueRandomEvent_SetValue? PocoInterface;

	private List<ISystemOption> _SystemOptionsCache;

	private bool _SystemOptionsInited;

	public override ESystemOptionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESystemOptionType.RogueRandomEvent;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override List<ISystemOption> SystemOptions
	{
		get
		{
			if (_SystemOptionsInited)
			{
				return _SystemOptionsCache;
			}
			_SystemOptionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISystemOption> systemOptions = FbInstance.SystemOptions;
				if (systemOptions != null)
				{
					_SystemOptionsCache = new List<ISystemOption>(systemOptions.Count);
					for (int i = 0; i < systemOptions.Count; i++)
					{
						_SystemOptionsCache.Add(ISystemOption.Create(systemOptions[i]));
					}
				}
			}
			else
			{
				_SystemOptionsCache = PocoInterface?.SystemOptions;
			}
			return _SystemOptionsCache;
		}
		set
		{
			GetOrCreatePoco().SystemOptions = value;
			_SystemOptionsInited = false;
		}
	}

	public override bool? KeepPreTalkItem
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepPreTalkItem;
			}
			return PocoInterface?.KeepPreTalkItem;
		}
		set
		{
			GetOrCreatePoco().KeepPreTalkItem = value;
		}
	}

	public virtual int EventId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EventId;
		}
		set
		{
			GetOrCreatePoco().EventId = value;
		}
	}

	private IPermanentRogueRandomEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPermanentRogueRandomEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPermanentRogueRandomEvent_SetValue());
	}

	public static IPermanentRogueRandomEvent Create(Aki.TDConfigMgr.Action.Fb.IPermanentRogueRandomEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPermanentRogueRandomEvent
		{
			FbInstance = instance
		};
	}

	public static IPermanentRogueRandomEvent CreateFromSetValue(IPermanentRogueRandomEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPermanentRogueRandomEvent
		{
			PocoInterface = value
		};
	}

	public new IPermanentRogueRandomEvent_SetValue ToSetValue()
	{
		return new IPermanentRogueRandomEvent_SetValue
		{
			Type = Type,
			SystemOptions = SystemOptions,
			KeepPreTalkItem = KeepPreTalkItem,
			EventId = EventId
		};
	}
}
