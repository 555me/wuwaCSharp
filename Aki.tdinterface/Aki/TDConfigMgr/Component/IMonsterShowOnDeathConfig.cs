using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterShowOnDeathConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMonsterShowOnDeathConfig? FbInstance;

	protected IMonsterShowOnDeathConfig_SetValue? PocoInterface;

	public virtual EMonsterShowOnDeathType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterShowOnDeathType.Effect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMonsterShowOnDeathConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterShowOnDeathConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterShowOnDeathConfig_SetValue());
	}

	public static IMonsterShowOnDeathConfig Create(Aki.TDConfigMgr.Component.Fb.IMonsterShowOnDeathConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterShowOnDeathConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterShowOnDeathConfig CreateFromSetValue(IMonsterShowOnDeathConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterShowOnDeathConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterShowOnDeathConfig_SetValue ToSetValue()
	{
		return new IMonsterShowOnDeathConfig_SetValue
		{
			Type = Type
		};
	}
}
