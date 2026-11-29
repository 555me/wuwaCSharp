using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PosAndRot : PosA
{
	protected new Aki.TDConfigMgr.Action.Fb.PosAndRot? FbInstance;

	protected new PosAndRot_SetValue? PocoInterface;

	public override float? X
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.X;
			}
			return PocoInterface?.X;
		}
		set
		{
			GetOrCreatePoco().X = value;
		}
	}

	public override float? Y
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Y;
			}
			return PocoInterface?.Y;
		}
		set
		{
			GetOrCreatePoco().Y = value;
		}
	}

	public override float? Z
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Z;
			}
			return PocoInterface?.Z;
		}
		set
		{
			GetOrCreatePoco().Z = value;
		}
	}

	public override float? A
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.A;
			}
			return PocoInterface?.A;
		}
		set
		{
			GetOrCreatePoco().A = value;
		}
	}

	public virtual float? Roll
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Roll;
			}
			return PocoInterface?.Roll;
		}
		set
		{
			GetOrCreatePoco().Roll = value;
		}
	}

	public virtual float? Pitch
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pitch;
			}
			return PocoInterface?.Pitch;
		}
		set
		{
			GetOrCreatePoco().Pitch = value;
		}
	}

	private PosAndRot_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PosAndRot 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PosAndRot_SetValue());
	}

	public static PosAndRot Create(Aki.TDConfigMgr.Action.Fb.PosAndRot? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PosAndRot
		{
			FbInstance = instance
		};
	}

	public static PosAndRot CreateFromSetValue(PosAndRot_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PosAndRot
		{
			PocoInterface = value
		};
	}

	public new PosAndRot_SetValue ToSetValue()
	{
		return new PosAndRot_SetValue
		{
			X = X,
			Y = Y,
			Z = Z,
			A = A,
			Roll = Roll,
			Pitch = Pitch
		};
	}
}
