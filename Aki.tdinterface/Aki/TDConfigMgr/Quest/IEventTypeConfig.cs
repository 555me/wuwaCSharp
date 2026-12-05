using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEventTypeConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IEventTypeConfig? FbInstance;

	protected IEventTypeConfig_SetValue? PocoInterface;

	public virtual ECommonEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonEventType.VarValueChange;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEventTypeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEventTypeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEventTypeConfig_SetValue());
	}

	public static IEventTypeConfig Create(Aki.TDConfigMgr.Quest.Fb.IEventTypeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEventTypeConfig
		{
			FbInstance = instance
		};
	}

	public static IEventTypeConfig CreateFromSetValue(IEventTypeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEventTypeConfig
		{
			PocoInterface = value
		};
	}

	public IEventTypeConfig_SetValue ToSetValue()
	{
		return new IEventTypeConfig_SetValue
		{
			Type = Type
		};
	}
}
