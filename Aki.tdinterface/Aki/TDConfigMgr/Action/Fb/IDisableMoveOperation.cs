using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableMoveOperation : IMoveOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableMoveOperation Instance;

	public override EMoveOperationType Type => (EMoveOperationType)Instance.Type;

	public virtual bool Forward => Instance.Forward;

	public virtual bool Back => Instance.Back;

	public virtual bool Left => Instance.Left;

	public virtual bool Right => Instance.Right;

	public virtual bool? ForceWalk
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ForceWalk;
		}
	}

	public virtual bool? ForceJog
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ForceJog;
		}
	}

	public virtual bool? ForbidSprint
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.ForbidSprint;
		}
	}

	public virtual bool? ForbidAndDisableSprint
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.ForbidAndDisableSprint;
		}
	}

	public virtual bool? ForbidAndDisableMotorcycleSprint
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.ForbidAndDisableMotorcycleSprint;
		}
	}

	public virtual bool? DisableClimbAndStep
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.DisableClimbAndStep;
		}
	}

	public static IDisableMoveOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableMoveOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableMoveOperation
		{
			Instance = instance.Value
		};
	}
}
