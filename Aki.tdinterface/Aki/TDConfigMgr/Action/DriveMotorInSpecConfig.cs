using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DriveMotorInSpecConfig : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DriveMotorInSpecConfig? FbInstance;

	protected DriveMotorInSpecConfig_SetValue? PocoInterface;

	public virtual IMotorParamsChangeConfig MotorParamsChangeConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MotorParamsChangeConfig;
			}
			return PocoInterface?.MotorParamsChangeConfig;
		}
		set
		{
			GetOrCreatePoco().MotorParamsChangeConfig = value;
		}
	}

	public virtual bool? IsEnableNitrogen
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnableNitrogen;
			}
			return PocoInterface?.IsEnableNitrogen;
		}
		set
		{
			GetOrCreatePoco().IsEnableNitrogen = value;
		}
	}

	public virtual List<EPlayerInputConstraintType>? DisableInput
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableInput;
			}
			return PocoInterface?.DisableInput;
		}
		set
		{
			GetOrCreatePoco().DisableInput = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual bool? IsAffectedByTimeStop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAffectedByTimeStop;
			}
			return PocoInterface?.IsAffectedByTimeStop;
		}
		set
		{
			GetOrCreatePoco().IsAffectedByTimeStop = value;
		}
	}

	public virtual bool? CanBeInterrupted
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanBeInterrupted;
			}
			return PocoInterface?.CanBeInterrupted;
		}
		set
		{
			GetOrCreatePoco().CanBeInterrupted = value;
		}
	}

	private DriveMotorInSpecConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DriveMotorInSpecConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DriveMotorInSpecConfig_SetValue());
	}

	public static DriveMotorInSpecConfig Create(Aki.TDConfigMgr.Action.Fb.DriveMotorInSpecConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DriveMotorInSpecConfig
		{
			FbInstance = instance
		};
	}

	public static DriveMotorInSpecConfig CreateFromSetValue(DriveMotorInSpecConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DriveMotorInSpecConfig
		{
			PocoInterface = value
		};
	}

	public DriveMotorInSpecConfig_SetValue ToSetValue()
	{
		return new DriveMotorInSpecConfig_SetValue
		{
			MotorParamsChangeConfig = MotorParamsChangeConfig,
			IsEnableNitrogen = IsEnableNitrogen,
			DisableInput = DisableInput,
			Duration = Duration,
			IsAffectedByTimeStop = IsAffectedByTimeStop,
			CanBeInterrupted = CanBeInterrupted
		};
	}
}
