using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDisableInRangeMotorRadioOperation : IMotorRadioOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableInRangeMotorRadioOperation? FbInstance;

	protected new IDisableInRangeMotorRadioOperation_SetValue? PocoInterface;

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

	public virtual IMotorRadioDisableRange DisableRangeType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableRangeType;
			}
			return PocoInterface?.DisableRangeType;
		}
		set
		{
			GetOrCreatePoco().DisableRangeType = value;
		}
	}

	private IDisableInRangeMotorRadioOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableInRangeMotorRadioOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableInRangeMotorRadioOperation_SetValue());
	}

	public static IDisableInRangeMotorRadioOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableInRangeMotorRadioOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableInRangeMotorRadioOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableInRangeMotorRadioOperation CreateFromSetValue(IDisableInRangeMotorRadioOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableInRangeMotorRadioOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableInRangeMotorRadioOperation_SetValue ToSetValue()
	{
		return new IDisableInRangeMotorRadioOperation_SetValue
		{
			Type = Type,
			RangeKey = RangeKey,
			DisableRangeType = DisableRangeType
		};
	}
}
