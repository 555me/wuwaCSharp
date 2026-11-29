using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDisableAllMotorRadioOperation : IMotorRadioOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableAllMotorRadioOperation? FbInstance;

	protected new IDisableAllMotorRadioOperation_SetValue? PocoInterface;

	public override EMotorRadioOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorRadioOperationType.EnableAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDisableAllMotorRadioOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableAllMotorRadioOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableAllMotorRadioOperation_SetValue());
	}

	public static IDisableAllMotorRadioOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableAllMotorRadioOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableAllMotorRadioOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableAllMotorRadioOperation CreateFromSetValue(IDisableAllMotorRadioOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableAllMotorRadioOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableAllMotorRadioOperation_SetValue ToSetValue()
	{
		return new IDisableAllMotorRadioOperation_SetValue
		{
			Type = Type
		};
	}
}
