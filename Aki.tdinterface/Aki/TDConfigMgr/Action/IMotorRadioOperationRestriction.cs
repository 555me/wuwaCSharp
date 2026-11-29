using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorRadioOperationRestriction
{
	protected Aki.TDConfigMgr.Action.Fb.IMotorRadioOperationRestriction? FbInstance;

	protected IMotorRadioOperationRestriction_SetValue? PocoInterface;

	public virtual EMotorRadioOperationType Type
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

	private IMotorRadioOperationRestriction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorRadioOperationRestriction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorRadioOperationRestriction_SetValue());
	}

	public static IMotorRadioOperationRestriction Create(Aki.TDConfigMgr.Action.Fb.IMotorRadioOperationRestriction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorRadioOperationRestriction
		{
			FbInstance = instance
		};
	}

	public static IMotorRadioOperationRestriction CreateFromSetValue(IMotorRadioOperationRestriction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorRadioOperationRestriction
		{
			PocoInterface = value
		};
	}

	public IMotorRadioOperationRestriction_SetValue ToSetValue()
	{
		return new IMotorRadioOperationRestriction_SetValue
		{
			Type = Type
		};
	}
}
