using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITeleCtrlTriggerConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ITeleCtrlTriggerConfig? FbInstance;

	protected ITeleCtrlTriggerConfig_SetValue? PocoInterface;

	public virtual ETeleCtrlTriggerType Type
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

	private ITeleCtrlTriggerConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleCtrlTriggerConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleCtrlTriggerConfig_SetValue());
	}

	public static ITeleCtrlTriggerConfig Create(Aki.TDConfigMgr.Component.Fb.ITeleCtrlTriggerConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleCtrlTriggerConfig
		{
			FbInstance = instance
		};
	}

	public static ITeleCtrlTriggerConfig CreateFromSetValue(ITeleCtrlTriggerConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleCtrlTriggerConfig
		{
			PocoInterface = value
		};
	}

	public ITeleCtrlTriggerConfig_SetValue ToSetValue()
	{
		return new ITeleCtrlTriggerConfig_SetValue
		{
			Type = Type
		};
	}
}
