using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorSoarInWindFieldExitWindField : IMotorSoarInWindFieldControlType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorSoarInWindFieldExitWindField? FbInstance;

	protected new IMotorSoarInWindFieldExitWindField_SetValue? PocoInterface;

	public override EMotorSoarInWindFieldControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorSoarInWindFieldControlType.EnterWindField;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMotorSoarInWindFieldExitWindField_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorSoarInWindFieldExitWindField 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorSoarInWindFieldExitWindField_SetValue());
	}

	public static IMotorSoarInWindFieldExitWindField Create(Aki.TDConfigMgr.Action.Fb.IMotorSoarInWindFieldExitWindField? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorSoarInWindFieldExitWindField
		{
			FbInstance = instance
		};
	}

	public static IMotorSoarInWindFieldExitWindField CreateFromSetValue(IMotorSoarInWindFieldExitWindField_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorSoarInWindFieldExitWindField
		{
			PocoInterface = value
		};
	}

	public new IMotorSoarInWindFieldExitWindField_SetValue ToSetValue()
	{
		return new IMotorSoarInWindFieldExitWindField_SetValue
		{
			Type = Type
		};
	}
}
