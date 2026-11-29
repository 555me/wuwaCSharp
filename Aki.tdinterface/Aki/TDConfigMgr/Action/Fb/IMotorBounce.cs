using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorBounce : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorBounce Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int Height => Instance.Height;

	public virtual float? Time
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Time;
		}
	}

	public virtual string? MotionCurve => Instance.MotionCurve;

	public virtual EMotorBounceSkillType? SkillType
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EMotorBounceSkillType)Instance.SkillType;
		}
	}

	public static IMotorBounce Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorBounce? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorBounce
		{
			Instance = instance.Value
		};
	}
}
