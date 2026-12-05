using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISkyboxDistanceTrigger : ISkyboxTrigger
{
	protected new Aki.TDConfigMgr.Component.Fb.ISkyboxDistanceTrigger? FbInstance;

	protected new ISkyboxDistanceTrigger_SetValue? PocoInterface;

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

	public virtual float Distance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Distance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Distance;
		}
		set
		{
			GetOrCreatePoco().Distance = value;
		}
	}

	private ISkyboxDistanceTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISkyboxDistanceTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISkyboxDistanceTrigger_SetValue());
	}

	public static ISkyboxDistanceTrigger Create(Aki.TDConfigMgr.Component.Fb.ISkyboxDistanceTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISkyboxDistanceTrigger
		{
			FbInstance = instance
		};
	}

	public static ISkyboxDistanceTrigger CreateFromSetValue(ISkyboxDistanceTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISkyboxDistanceTrigger
		{
			PocoInterface = value
		};
	}

	public new ISkyboxDistanceTrigger_SetValue ToSetValue()
	{
		return new ISkyboxDistanceTrigger_SetValue
		{
			Type = Type,
			Distance = Distance
		};
	}
}
