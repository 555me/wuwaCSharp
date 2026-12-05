using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISkyboxTrigger
{
	protected Aki.TDConfigMgr.Component.Fb.ISkyboxTrigger? FbInstance;

	protected ISkyboxTrigger_SetValue? PocoInterface;

	public virtual ETriggerMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETriggerMode.Distance;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISkyboxTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISkyboxTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISkyboxTrigger_SetValue());
	}

	public static ISkyboxTrigger Create(Aki.TDConfigMgr.Component.Fb.ISkyboxTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISkyboxTrigger
		{
			FbInstance = instance
		};
	}

	public static ISkyboxTrigger CreateFromSetValue(ISkyboxTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISkyboxTrigger
		{
			PocoInterface = value
		};
	}

	public ISkyboxTrigger_SetValue ToSetValue()
	{
		return new ISkyboxTrigger_SetValue
		{
			Type = Type
		};
	}
}
