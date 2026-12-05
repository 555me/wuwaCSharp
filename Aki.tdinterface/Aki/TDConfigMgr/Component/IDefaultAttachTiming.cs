using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDefaultAttachTiming : IAttachTiming
{
	protected new Aki.TDConfigMgr.Component.Fb.IDefaultAttachTiming? FbInstance;

	protected new IDefaultAttachTiming_SetValue? PocoInterface;

	public override EAttachTimingType Type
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

	private IDefaultAttachTiming_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDefaultAttachTiming 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDefaultAttachTiming_SetValue());
	}

	public static IDefaultAttachTiming Create(Aki.TDConfigMgr.Component.Fb.IDefaultAttachTiming? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDefaultAttachTiming
		{
			FbInstance = instance
		};
	}

	public static IDefaultAttachTiming CreateFromSetValue(IDefaultAttachTiming_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDefaultAttachTiming
		{
			PocoInterface = value
		};
	}

	public new IDefaultAttachTiming_SetValue ToSetValue()
	{
		return new IDefaultAttachTiming_SetValue
		{
			Type = Type
		};
	}
}
