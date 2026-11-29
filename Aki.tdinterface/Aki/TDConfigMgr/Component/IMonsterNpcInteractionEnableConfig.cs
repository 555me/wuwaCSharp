using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterNpcInteractionEnableConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionEnableConfig? FbInstance;

	protected IMonsterNpcInteractionEnableConfig_SetValue? PocoInterface;

	public virtual List<IMonsterNpcInteractionConfig> Interactions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Interactions;
			}
			return PocoInterface?.Interactions;
		}
		set
		{
			GetOrCreatePoco().Interactions = value;
		}
	}

	private IMonsterNpcInteractionEnableConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteractionEnableConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteractionEnableConfig_SetValue());
	}

	public static IMonsterNpcInteractionEnableConfig Create(Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionEnableConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionEnableConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteractionEnableConfig CreateFromSetValue(IMonsterNpcInteractionEnableConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionEnableConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterNpcInteractionEnableConfig_SetValue ToSetValue()
	{
		return new IMonsterNpcInteractionEnableConfig_SetValue
		{
			Interactions = Interactions
		};
	}
}
