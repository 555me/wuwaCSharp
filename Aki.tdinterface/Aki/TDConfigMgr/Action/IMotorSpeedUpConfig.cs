using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorSpeedUpConfig : IMotorParamsChangeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorSpeedUpConfig? FbInstance;

	protected new IMotorSpeedUpConfig_SetValue? PocoInterface;

	public override EMotorParamsChangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorParamsChangeType.SpeedUp;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EMotorSpeedUpConfigTag SpeedUpTagId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpeedUpTagId;
			}
			if (PocoInterface == null)
			{
				return (EMotorSpeedUpConfigTag)0;
			}
			return PocoInterface.SpeedUpTagId;
		}
		set
		{
			GetOrCreatePoco().SpeedUpTagId = value;
		}
	}

	private IMotorSpeedUpConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorSpeedUpConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorSpeedUpConfig_SetValue());
	}

	public static IMotorSpeedUpConfig Create(Aki.TDConfigMgr.Action.Fb.IMotorSpeedUpConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorSpeedUpConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorSpeedUpConfig CreateFromSetValue(IMotorSpeedUpConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorSpeedUpConfig
		{
			PocoInterface = value
		};
	}

	public new IMotorSpeedUpConfig_SetValue ToSetValue()
	{
		return new IMotorSpeedUpConfig_SetValue
		{
			Type = Type,
			SpeedUpTagId = SpeedUpTagId
		};
	}
}
