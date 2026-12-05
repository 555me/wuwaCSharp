using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISkyboxGlobalTrigger : ISkyboxTrigger
{
	protected new Aki.TDConfigMgr.Component.Fb.ISkyboxGlobalTrigger? FbInstance;

	protected new ISkyboxGlobalTrigger_SetValue? PocoInterface;

	public override ETriggerMode Type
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

	private ISkyboxGlobalTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISkyboxGlobalTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISkyboxGlobalTrigger_SetValue());
	}

	public static ISkyboxGlobalTrigger Create(Aki.TDConfigMgr.Component.Fb.ISkyboxGlobalTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISkyboxGlobalTrigger
		{
			FbInstance = instance
		};
	}

	public static ISkyboxGlobalTrigger CreateFromSetValue(ISkyboxGlobalTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISkyboxGlobalTrigger
		{
			PocoInterface = value
		};
	}

	public new ISkyboxGlobalTrigger_SetValue ToSetValue()
	{
		return new ISkyboxGlobalTrigger_SetValue
		{
			Type = Type
		};
	}
}
