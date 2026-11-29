using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAkEventTypeConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAkEventTypeConfig? FbInstance;

	protected IAkEventTypeConfig_SetValue? PocoInterface;

	public virtual EAkEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAkEventType.Point;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAkEventTypeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAkEventTypeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAkEventTypeConfig_SetValue());
	}

	public static IAkEventTypeConfig Create(Aki.TDConfigMgr.Component.Fb.IAkEventTypeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAkEventTypeConfig
		{
			FbInstance = instance
		};
	}

	public static IAkEventTypeConfig CreateFromSetValue(IAkEventTypeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAkEventTypeConfig
		{
			PocoInterface = value
		};
	}

	public IAkEventTypeConfig_SetValue ToSetValue()
	{
		return new IAkEventTypeConfig_SetValue
		{
			Type = Type
		};
	}
}
