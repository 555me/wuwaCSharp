using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRangedRandom
{
	protected Aki.TDConfigMgr.Component.Fb.IRangedRandom? FbInstance;

	protected IRangedRandom_SetValue? PocoInterface;

	public virtual float Left
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Left;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Left;
		}
		set
		{
			GetOrCreatePoco().Left = value;
		}
	}

	public virtual float Right
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Right;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Right;
		}
		set
		{
			GetOrCreatePoco().Right = value;
		}
	}

	private IRangedRandom_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRangedRandom 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRangedRandom_SetValue());
	}

	public static IRangedRandom Create(Aki.TDConfigMgr.Component.Fb.IRangedRandom? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRangedRandom
		{
			FbInstance = instance
		};
	}

	public static IRangedRandom CreateFromSetValue(IRangedRandom_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRangedRandom
		{
			PocoInterface = value
		};
	}

	public IRangedRandom_SetValue ToSetValue()
	{
		return new IRangedRandom_SetValue
		{
			Left = Left,
			Right = Right
		};
	}
}
