using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISystemOptionType
{
	protected Aki.TDConfigMgr.Action.Fb.ISystemOptionType? FbInstance;

	protected ISystemOptionType_SetValue? PocoInterface;

	private List<ISystemOption> _SystemOptionsCache;

	private bool _SystemOptionsInited;

	public virtual ESystemOptionType Type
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

	public virtual List<ISystemOption> SystemOptions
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

	public virtual bool? KeepPreTalkItem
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

	private ISystemOptionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISystemOptionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISystemOptionType_SetValue());
	}

	public static ISystemOptionType Create(Aki.TDConfigMgr.Action.Fb.ISystemOptionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISystemOptionType
		{
			FbInstance = instance
		};
	}

	public static ISystemOptionType CreateFromSetValue(ISystemOptionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISystemOptionType
		{
			PocoInterface = value
		};
	}

	public ISystemOptionType_SetValue ToSetValue()
	{
		return new ISystemOptionType_SetValue
		{
			Type = Type,
			SystemOptions = SystemOptions,
			KeepPreTalkItem = KeepPreTalkItem
		};
	}
}
