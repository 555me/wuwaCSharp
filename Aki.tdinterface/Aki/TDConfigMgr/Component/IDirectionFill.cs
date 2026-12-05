using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDirectionFill : IFillType
{
	protected new Aki.TDConfigMgr.Component.Fb.IDirectionFill? FbInstance;

	protected new IDirectionFill_SetValue? PocoInterface;

	public override EFillType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFillType.Fixed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool W
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.W;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.W;
		}
		set
		{
			GetOrCreatePoco().W = value;
		}
	}

	public virtual bool S
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.S;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.S;
		}
		set
		{
			GetOrCreatePoco().S = value;
		}
	}

	public virtual bool A
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.A;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.A;
		}
		set
		{
			GetOrCreatePoco().A = value;
		}
	}

	public virtual bool D
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.D;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.D;
		}
		set
		{
			GetOrCreatePoco().D = value;
		}
	}

	private IDirectionFill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDirectionFill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDirectionFill_SetValue());
	}

	public static IDirectionFill Create(Aki.TDConfigMgr.Component.Fb.IDirectionFill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDirectionFill
		{
			FbInstance = instance
		};
	}

	public static IDirectionFill CreateFromSetValue(IDirectionFill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDirectionFill
		{
			PocoInterface = value
		};
	}

	public new IDirectionFill_SetValue ToSetValue()
	{
		return new IDirectionFill_SetValue
		{
			Type = Type,
			W = W,
			S = S,
			A = A,
			D = D
		};
	}
}
