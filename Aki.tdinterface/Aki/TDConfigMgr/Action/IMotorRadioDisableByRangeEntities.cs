using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorRadioDisableByRangeEntities : IMotorRadioDisableRange
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorRadioDisableByRangeEntities? FbInstance;

	protected new IMotorRadioDisableByRangeEntities_SetValue? PocoInterface;

	public override EMotorRadioDisableRangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorRadioDisableRangeType.ByAreaId;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> RangeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntities;
			}
			return PocoInterface?.RangeEntities;
		}
		set
		{
			GetOrCreatePoco().RangeEntities = value;
		}
	}

	private IMotorRadioDisableByRangeEntities_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorRadioDisableByRangeEntities 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorRadioDisableByRangeEntities_SetValue());
	}

	public static IMotorRadioDisableByRangeEntities Create(Aki.TDConfigMgr.Action.Fb.IMotorRadioDisableByRangeEntities? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorRadioDisableByRangeEntities
		{
			FbInstance = instance
		};
	}

	public static IMotorRadioDisableByRangeEntities CreateFromSetValue(IMotorRadioDisableByRangeEntities_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorRadioDisableByRangeEntities
		{
			PocoInterface = value
		};
	}

	public new IMotorRadioDisableByRangeEntities_SetValue ToSetValue()
	{
		return new IMotorRadioDisableByRangeEntities_SetValue
		{
			Type = Type,
			RangeEntities = RangeEntities
		};
	}
}
