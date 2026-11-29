using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorConstraintConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMotorConstraintConfig? FbInstance;

	protected IMotorConstraintConfig_SetValue? PocoInterface;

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

	private IMotorConstraintConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorConstraintConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorConstraintConfig_SetValue());
	}

	public static IMotorConstraintConfig Create(Aki.TDConfigMgr.Action.Fb.IMotorConstraintConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorConstraintConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorConstraintConfig CreateFromSetValue(IMotorConstraintConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorConstraintConfig
		{
			PocoInterface = value
		};
	}

	public IMotorConstraintConfig_SetValue ToSetValue()
	{
		return new IMotorConstraintConfig_SetValue
		{
			DisableInput = DisableInput
		};
	}
}
