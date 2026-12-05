using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcSpecialMarkTriggerBlueprintFootprintEvent : INpcSpecialMarkBase
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcSpecialMarkTriggerBlueprintFootprintEvent? FbInstance;

	protected new INpcSpecialMarkTriggerBlueprintFootprintEvent_SetValue? PocoInterface;

	public override ESpecialNpcMarkType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialNpcMarkType.TrafficLight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string ConfigDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ConfigDa;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ConfigDa;
		}
		set
		{
			GetOrCreatePoco().ConfigDa = value;
		}
	}

	private INpcSpecialMarkTriggerBlueprintFootprintEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcSpecialMarkTriggerBlueprintFootprintEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcSpecialMarkTriggerBlueprintFootprintEvent_SetValue());
	}

	public static INpcSpecialMarkTriggerBlueprintFootprintEvent Create(Aki.TDConfigMgr.Component.Fb.INpcSpecialMarkTriggerBlueprintFootprintEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcSpecialMarkTriggerBlueprintFootprintEvent
		{
			FbInstance = instance
		};
	}

	public static INpcSpecialMarkTriggerBlueprintFootprintEvent CreateFromSetValue(INpcSpecialMarkTriggerBlueprintFootprintEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcSpecialMarkTriggerBlueprintFootprintEvent
		{
			PocoInterface = value
		};
	}

	public new INpcSpecialMarkTriggerBlueprintFootprintEvent_SetValue ToSetValue()
	{
		return new INpcSpecialMarkTriggerBlueprintFootprintEvent_SetValue
		{
			Type = Type,
			ConfigDa = ConfigDa
		};
	}
}
