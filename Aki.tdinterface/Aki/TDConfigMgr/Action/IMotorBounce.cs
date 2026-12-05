using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorBounce : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorBounce? FbInstance;

	protected new IMotorBounce_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Height
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Height;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Height;
		}
		set
		{
			GetOrCreatePoco().Height = value;
		}
	}

	public virtual float? Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			return PocoInterface?.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	public virtual string? MotionCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MotionCurve;
			}
			return PocoInterface?.MotionCurve;
		}
		set
		{
			GetOrCreatePoco().MotionCurve = value;
		}
	}

	public virtual EMotorBounceSkillType? SkillType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillType;
			}
			return PocoInterface?.SkillType;
		}
		set
		{
			GetOrCreatePoco().SkillType = value;
		}
	}

	private IMotorBounce_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorBounce 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorBounce_SetValue());
	}

	public static IMotorBounce Create(Aki.TDConfigMgr.Action.Fb.IMotorBounce? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorBounce
		{
			FbInstance = instance
		};
	}

	public static IMotorBounce CreateFromSetValue(IMotorBounce_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorBounce
		{
			PocoInterface = value
		};
	}

	public new IMotorBounce_SetValue ToSetValue()
	{
		return new IMotorBounce_SetValue
		{
			Type = Type,
			Height = Height,
			Time = Time,
			MotionCurve = MotionCurve,
			SkillType = SkillType
		};
	}
}
