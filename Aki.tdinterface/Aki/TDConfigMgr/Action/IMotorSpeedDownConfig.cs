using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorSpeedDownConfig : IMotorParamsChangeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorSpeedDownConfig? FbInstance;

	protected new IMotorSpeedDownConfig_SetValue? PocoInterface;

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

	public virtual EMotorSpeedDownConfig SpeedDownTagId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpeedDownTagId;
			}
			if (PocoInterface == null)
			{
				return (EMotorSpeedDownConfig)0;
			}
			return PocoInterface.SpeedDownTagId;
		}
		set
		{
			GetOrCreatePoco().SpeedDownTagId = value;
		}
	}

	private IMotorSpeedDownConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorSpeedDownConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorSpeedDownConfig_SetValue());
	}

	public static IMotorSpeedDownConfig Create(Aki.TDConfigMgr.Action.Fb.IMotorSpeedDownConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorSpeedDownConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorSpeedDownConfig CreateFromSetValue(IMotorSpeedDownConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorSpeedDownConfig
		{
			PocoInterface = value
		};
	}

	public new IMotorSpeedDownConfig_SetValue ToSetValue()
	{
		return new IMotorSpeedDownConfig_SetValue
		{
			Type = Type,
			SpeedDownTagId = SpeedDownTagId
		};
	}
}
