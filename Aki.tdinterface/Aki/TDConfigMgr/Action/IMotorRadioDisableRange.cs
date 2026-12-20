using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorRadioDisableRange
{
	protected Aki.TDConfigMgr.Action.Fb.IMotorRadioDisableRange? FbInstance;

	protected IMotorRadioDisableRange_SetValue? PocoInterface;

	public virtual EMotorRadioDisableRangeType Type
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

	private IMotorRadioDisableRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMotorRadioDisableRange_SetValue());
	}

	public static IMotorRadioDisableRange Create(Aki.TDConfigMgr.Action.Fb.IMotorRadioDisableRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorRadioDisableRange
		{
			FbInstance = instance
		};
	}

	public static IMotorRadioDisableRange CreateFromSetValue(IMotorRadioDisableRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorRadioDisableRange
		{
			PocoInterface = value
		};
	}

	public IMotorRadioDisableRange_SetValue ToSetValue()
	{
		return new IMotorRadioDisableRange_SetValue
		{
			Type = Type
		};
	}
}
