using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFaceToTargetMotorInteractConstraint : IMotorInteractConstraintType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFaceToTargetMotorInteractConstraint? FbInstance;

	protected new IFaceToTargetMotorInteractConstraint_SetValue? PocoInterface;

	public override EMotorInteractConstraintType Type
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

	public virtual ITargetEntityType Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual float Angle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Angle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Angle;
		}
		set
		{
			GetOrCreatePoco().Angle = value;
		}
	}

	private IFaceToTargetMotorInteractConstraint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFaceToTargetMotorInteractConstraint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFaceToTargetMotorInteractConstraint_SetValue());
	}

	public static IFaceToTargetMotorInteractConstraint Create(Aki.TDConfigMgr.Component.Fb.IFaceToTargetMotorInteractConstraint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaceToTargetMotorInteractConstraint
		{
			FbInstance = instance
		};
	}

	public static IFaceToTargetMotorInteractConstraint CreateFromSetValue(IFaceToTargetMotorInteractConstraint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFaceToTargetMotorInteractConstraint
		{
			PocoInterface = value
		};
	}

	public new IFaceToTargetMotorInteractConstraint_SetValue ToSetValue()
	{
		return new IFaceToTargetMotorInteractConstraint_SetValue
		{
			Type = Type,
			Target = Target,
			Angle = Angle
		};
	}
}
