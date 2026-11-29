using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAttachTiming
{
	protected Aki.TDConfigMgr.Component.Fb.IAttachTiming? FbInstance;

	protected IAttachTiming_SetValue? PocoInterface;

	public virtual EAttachTimingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAttachTimingType.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAttachTiming_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAttachTiming 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAttachTiming_SetValue());
	}

	public static IAttachTiming Create(Aki.TDConfigMgr.Component.Fb.IAttachTiming? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAttachTiming
		{
			FbInstance = instance
		};
	}

	public static IAttachTiming CreateFromSetValue(IAttachTiming_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAttachTiming
		{
			PocoInterface = value
		};
	}

	public IAttachTiming_SetValue ToSetValue()
	{
		return new IAttachTiming_SetValue
		{
			Type = Type
		};
	}
}
