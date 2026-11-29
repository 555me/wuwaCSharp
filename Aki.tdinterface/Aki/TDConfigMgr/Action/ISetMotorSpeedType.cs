using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetMotorSpeedType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetMotorSpeedType? FbInstance;

	protected ISetMotorSpeedType_SetValue? PocoInterface;

	public virtual EMotorSpeedType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorSpeedType.TargetSpeed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISetMotorSpeedType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetMotorSpeedType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetMotorSpeedType_SetValue());
	}

	public static ISetMotorSpeedType Create(Aki.TDConfigMgr.Action.Fb.ISetMotorSpeedType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetMotorSpeedType
		{
			FbInstance = instance
		};
	}

	public static ISetMotorSpeedType CreateFromSetValue(ISetMotorSpeedType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetMotorSpeedType
		{
			PocoInterface = value
		};
	}

	public ISetMotorSpeedType_SetValue ToSetValue()
	{
		return new ISetMotorSpeedType_SetValue
		{
			Type = Type
		};
	}
}
