using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IComponentConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IComponentConfig? FbInstance;

	protected IComponentConfig_SetValue? PocoInterface;

	public virtual List<EAction> BaseActions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BaseActions;
			}
			return PocoInterface?.BaseActions;
		}
		set
		{
			GetOrCreatePoco().BaseActions = value;
		}
	}

	public virtual string ActionsByComponent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActionsByComponent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ActionsByComponent;
		}
		set
		{
			GetOrCreatePoco().ActionsByComponent = value;
		}
	}

	private IComponentConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IComponentConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IComponentConfig_SetValue());
	}

	public static IComponentConfig Create(Aki.TDConfigMgr.Component.Fb.IComponentConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IComponentConfig
		{
			FbInstance = instance
		};
	}

	public static IComponentConfig CreateFromSetValue(IComponentConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IComponentConfig
		{
			PocoInterface = value
		};
	}

	public IComponentConfig_SetValue ToSetValue()
	{
		return new IComponentConfig_SetValue
		{
			BaseActions = BaseActions,
			ActionsByComponent = ActionsByComponent
		};
	}
}
