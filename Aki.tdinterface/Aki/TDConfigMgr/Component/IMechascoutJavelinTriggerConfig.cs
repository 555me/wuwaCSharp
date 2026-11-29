using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechascoutJavelinTriggerConfig : ITeleCtrlTriggerConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechascoutJavelinTriggerConfig? FbInstance;

	protected new IMechascoutJavelinTriggerConfig_SetValue? PocoInterface;

	public override ETeleCtrlTriggerType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleCtrlTriggerType.MechascoutJavelin;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMechascoutJavelinTriggerConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechascoutJavelinTriggerConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechascoutJavelinTriggerConfig_SetValue());
	}

	public static IMechascoutJavelinTriggerConfig Create(Aki.TDConfigMgr.Component.Fb.IMechascoutJavelinTriggerConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechascoutJavelinTriggerConfig
		{
			FbInstance = instance
		};
	}

	public static IMechascoutJavelinTriggerConfig CreateFromSetValue(IMechascoutJavelinTriggerConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechascoutJavelinTriggerConfig
		{
			PocoInterface = value
		};
	}

	public new IMechascoutJavelinTriggerConfig_SetValue ToSetValue()
	{
		return new IMechascoutJavelinTriggerConfig_SetValue
		{
			Type = Type
		};
	}
}
