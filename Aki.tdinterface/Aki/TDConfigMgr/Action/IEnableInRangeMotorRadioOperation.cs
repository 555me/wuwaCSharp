using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableInRangeMotorRadioOperation : IMotorRadioOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableInRangeMotorRadioOperation? FbInstance;

	protected new IEnableInRangeMotorRadioOperation_SetValue? PocoInterface;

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

	public virtual string RangeKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RangeKey;
		}
		set
		{
			GetOrCreatePoco().RangeKey = value;
		}
	}

	private IEnableInRangeMotorRadioOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableInRangeMotorRadioOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableInRangeMotorRadioOperation_SetValue());
	}

	public static IEnableInRangeMotorRadioOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableInRangeMotorRadioOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableInRangeMotorRadioOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableInRangeMotorRadioOperation CreateFromSetValue(IEnableInRangeMotorRadioOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableInRangeMotorRadioOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableInRangeMotorRadioOperation_SetValue ToSetValue()
	{
		return new IEnableInRangeMotorRadioOperation_SetValue
		{
			Type = Type,
			RangeKey = RangeKey
		};
	}
}
