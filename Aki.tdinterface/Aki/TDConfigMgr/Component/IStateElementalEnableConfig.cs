using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateElementalEnableConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IStateElementalEnableConfig? FbInstance;

	protected IStateElementalEnableConfig_SetValue? PocoInterface;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual bool ElementalEnable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ElementalEnable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.ElementalEnable;
		}
		set
		{
			GetOrCreatePoco().ElementalEnable = value;
		}
	}

	private IStateElementalEnableConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateElementalEnableConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateElementalEnableConfig_SetValue());
	}

	public static IStateElementalEnableConfig Create(Aki.TDConfigMgr.Component.Fb.IStateElementalEnableConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateElementalEnableConfig
		{
			FbInstance = instance
		};
	}

	public static IStateElementalEnableConfig CreateFromSetValue(IStateElementalEnableConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateElementalEnableConfig
		{
			PocoInterface = value
		};
	}

	public IStateElementalEnableConfig_SetValue ToSetValue()
	{
		return new IStateElementalEnableConfig_SetValue
		{
			State = State,
			ElementalEnable = ElementalEnable
		};
	}
}
