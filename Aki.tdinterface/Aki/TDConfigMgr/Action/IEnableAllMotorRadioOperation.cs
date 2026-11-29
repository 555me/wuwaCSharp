using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableAllMotorRadioOperation : IMotorRadioOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableAllMotorRadioOperation? FbInstance;

	protected new IEnableAllMotorRadioOperation_SetValue? PocoInterface;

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

	private IEnableAllMotorRadioOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableAllMotorRadioOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableAllMotorRadioOperation_SetValue());
	}

	public static IEnableAllMotorRadioOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableAllMotorRadioOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableAllMotorRadioOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableAllMotorRadioOperation CreateFromSetValue(IEnableAllMotorRadioOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableAllMotorRadioOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableAllMotorRadioOperation_SetValue ToSetValue()
	{
		return new IEnableAllMotorRadioOperation_SetValue
		{
			Type = Type
		};
	}
}
