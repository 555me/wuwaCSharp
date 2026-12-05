using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PosAndRot : PosA
{
	private IPosAndRot Instance;

	public override float? X
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.X;
		}
	}

	public override float? Y
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Y;
		}
	}

	public override float? Z
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Z;
		}
	}

	public override float? A
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.A;
		}
	}

	public virtual float? Roll
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.Roll;
		}
	}

	public virtual float? Pitch
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.Pitch;
		}
	}

	public static PosAndRot Create(IPosAndRot? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PosAndRot
		{
			Instance = instance.Value
		};
	}
}
