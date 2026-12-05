using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityMatchConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityMatchConfig? FbInstance;

	protected IEntityMatchConfig_SetValue? PocoInterface;

	public virtual EEntityMatchType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityMatchType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEntityMatchConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityMatchConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityMatchConfig_SetValue());
	}

	public static IEntityMatchConfig Create(Aki.TDConfigMgr.Component.Fb.IEntityMatchConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityMatchConfig
		{
			FbInstance = instance
		};
	}

	public static IEntityMatchConfig CreateFromSetValue(IEntityMatchConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityMatchConfig
		{
			PocoInterface = value
		};
	}

	public IEntityMatchConfig_SetValue ToSetValue()
	{
		return new IEntityMatchConfig_SetValue
		{
			Type = Type
		};
	}
}
