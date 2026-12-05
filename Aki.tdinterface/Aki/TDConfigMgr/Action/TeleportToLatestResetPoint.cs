using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TeleportToLatestResetPoint : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TeleportToLatestResetPoint? FbInstance;

	protected TeleportToLatestResetPoint_SetValue? PocoInterface;

	private ITeleportToLatestResetPointDirectly _OptionCache;

	private bool _OptionInited;

	public virtual ITeleportToLatestResetPointDirectly Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			if (FbInstance != null)
			{
				_OptionCache = ITeleportToLatestResetPointDirectly.Create(FbInstance.Option);
			}
			else
			{
				_OptionCache = PocoInterface?.Option;
			}
			return _OptionCache;
		}
		set
		{
			GetOrCreatePoco().Option = value;
			_OptionInited = false;
		}
	}

	private TeleportToLatestResetPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TeleportToLatestResetPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TeleportToLatestResetPoint_SetValue());
	}

	public static TeleportToLatestResetPoint Create(Aki.TDConfigMgr.Action.Fb.TeleportToLatestResetPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TeleportToLatestResetPoint
		{
			FbInstance = instance
		};
	}

	public static TeleportToLatestResetPoint CreateFromSetValue(TeleportToLatestResetPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TeleportToLatestResetPoint
		{
			PocoInterface = value
		};
	}

	public TeleportToLatestResetPoint_SetValue ToSetValue()
	{
		return new TeleportToLatestResetPoint_SetValue
		{
			Option = Option
		};
	}
}
