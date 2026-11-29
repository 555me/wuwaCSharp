using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGravityControlOption : ISystemOptionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IGravityControlOption? FbInstance;

	protected new IGravityControlOption_SetValue? PocoInterface;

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

	private IGravityControlOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGravityControlOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGravityControlOption_SetValue());
	}

	public static IGravityControlOption Create(Aki.TDConfigMgr.Action.Fb.IGravityControlOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGravityControlOption
		{
			FbInstance = instance
		};
	}

	public static IGravityControlOption CreateFromSetValue(IGravityControlOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGravityControlOption
		{
			PocoInterface = value
		};
	}

	public new IGravityControlOption_SetValue ToSetValue()
	{
		return new IGravityControlOption_SetValue
		{
			Type = Type,
			SystemOptions = SystemOptions,
			KeepPreTalkItem = KeepPreTalkItem
		};
	}
}
