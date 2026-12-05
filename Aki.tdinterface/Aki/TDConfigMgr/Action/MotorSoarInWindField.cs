using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class MotorSoarInWindField : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.MotorSoarInWindField? FbInstance;

	protected MotorSoarInWindField_SetValue? PocoInterface;

	public virtual IMotorSoarInWindFieldControlType ControlType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ControlType;
			}
			return PocoInterface?.ControlType;
		}
		set
		{
			GetOrCreatePoco().ControlType = value;
		}
	}

	private MotorSoarInWindField_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("MotorSoarInWindField 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new MotorSoarInWindField_SetValue());
	}

	public static MotorSoarInWindField Create(Aki.TDConfigMgr.Action.Fb.MotorSoarInWindField? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new MotorSoarInWindField
		{
			FbInstance = instance
		};
	}

	public static MotorSoarInWindField CreateFromSetValue(MotorSoarInWindField_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new MotorSoarInWindField
		{
			PocoInterface = value
		};
	}

	public MotorSoarInWindField_SetValue ToSetValue()
	{
		return new MotorSoarInWindField_SetValue
		{
			ControlType = ControlType
		};
	}
}
