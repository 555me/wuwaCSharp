using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorRadioDisableByAreaId : IMotorRadioDisableRange
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorRadioDisableByAreaId? FbInstance;

	protected new IMotorRadioDisableByAreaId_SetValue? PocoInterface;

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

	public virtual List<int> AreaIdList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaIdList;
			}
			return PocoInterface?.AreaIdList;
		}
		set
		{
			GetOrCreatePoco().AreaIdList = value;
		}
	}

	private IMotorRadioDisableByAreaId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorRadioDisableByAreaId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorRadioDisableByAreaId_SetValue());
	}

	public static IMotorRadioDisableByAreaId Create(Aki.TDConfigMgr.Action.Fb.IMotorRadioDisableByAreaId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorRadioDisableByAreaId
		{
			FbInstance = instance
		};
	}

	public static IMotorRadioDisableByAreaId CreateFromSetValue(IMotorRadioDisableByAreaId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorRadioDisableByAreaId
		{
			PocoInterface = value
		};
	}

	public new IMotorRadioDisableByAreaId_SetValue ToSetValue()
	{
		return new IMotorRadioDisableByAreaId_SetValue
		{
			Type = Type,
			AreaIdList = AreaIdList
		};
	}
}
