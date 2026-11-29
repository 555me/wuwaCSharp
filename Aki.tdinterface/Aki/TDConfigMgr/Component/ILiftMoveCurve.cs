using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILiftMoveCurve
{
	protected Aki.TDConfigMgr.Component.Fb.ILiftMoveCurve? FbInstance;

	protected ILiftMoveCurve_SetValue? PocoInterface;

	public virtual string Curve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Curve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Curve;
		}
		set
		{
			GetOrCreatePoco().Curve = value;
		}
	}

	public virtual float Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	private ILiftMoveCurve_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiftMoveCurve 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiftMoveCurve_SetValue());
	}

	public static ILiftMoveCurve Create(Aki.TDConfigMgr.Component.Fb.ILiftMoveCurve? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiftMoveCurve
		{
			FbInstance = instance
		};
	}

	public static ILiftMoveCurve CreateFromSetValue(ILiftMoveCurve_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiftMoveCurve
		{
			PocoInterface = value
		};
	}

	public ILiftMoveCurve_SetValue ToSetValue()
	{
		return new ILiftMoveCurve_SetValue
		{
			Curve = Curve,
			Time = Time
		};
	}
}
