using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechascoutExplosiveBarrelTriggerConfig : ITeleCtrlTriggerConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMechascoutExplosiveBarrelTriggerConfig? FbInstance;

	protected new IMechascoutExplosiveBarrelTriggerConfig_SetValue? PocoInterface;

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

	private IMechascoutExplosiveBarrelTriggerConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechascoutExplosiveBarrelTriggerConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechascoutExplosiveBarrelTriggerConfig_SetValue());
	}

	public static IMechascoutExplosiveBarrelTriggerConfig Create(Aki.TDConfigMgr.Component.Fb.IMechascoutExplosiveBarrelTriggerConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechascoutExplosiveBarrelTriggerConfig
		{
			FbInstance = instance
		};
	}

	public static IMechascoutExplosiveBarrelTriggerConfig CreateFromSetValue(IMechascoutExplosiveBarrelTriggerConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechascoutExplosiveBarrelTriggerConfig
		{
			PocoInterface = value
		};
	}

	public new IMechascoutExplosiveBarrelTriggerConfig_SetValue ToSetValue()
	{
		return new IMechascoutExplosiveBarrelTriggerConfig_SetValue
		{
			Type = Type
		};
	}
}
