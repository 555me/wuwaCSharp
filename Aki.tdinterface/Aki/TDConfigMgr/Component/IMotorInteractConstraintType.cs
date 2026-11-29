using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorInteractConstraintType
{
	protected Aki.TDConfigMgr.Component.Fb.IMotorInteractConstraintType? FbInstance;

	protected IMotorInteractConstraintType_SetValue? PocoInterface;

	public virtual EMotorInteractConstraintType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorInteractConstraintType.FaceToTarget;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMotorInteractConstraintType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorInteractConstraintType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorInteractConstraintType_SetValue());
	}

	public static IMotorInteractConstraintType Create(Aki.TDConfigMgr.Component.Fb.IMotorInteractConstraintType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorInteractConstraintType
		{
			FbInstance = instance
		};
	}

	public static IMotorInteractConstraintType CreateFromSetValue(IMotorInteractConstraintType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorInteractConstraintType
		{
			PocoInterface = value
		};
	}

	public IMotorInteractConstraintType_SetValue ToSetValue()
	{
		return new IMotorInteractConstraintType_SetValue
		{
			Type = Type
		};
	}
}
