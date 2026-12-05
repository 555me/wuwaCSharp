using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBaseCurve
{
	protected Aki.TDConfigMgr.Action.Fb.IBaseCurve? FbInstance;

	protected IBaseCurve_SetValue? PocoInterface;

	public virtual EBaseCurveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EBaseCurveType)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float N
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.N;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.N;
		}
		set
		{
			GetOrCreatePoco().N = value;
		}
	}

	public virtual string? CurveAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CurveAsset;
			}
			return PocoInterface?.CurveAsset;
		}
		set
		{
			GetOrCreatePoco().CurveAsset = value;
		}
	}

	private IBaseCurve_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBaseCurve 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBaseCurve_SetValue());
	}

	public static IBaseCurve Create(Aki.TDConfigMgr.Action.Fb.IBaseCurve? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBaseCurve
		{
			FbInstance = instance
		};
	}

	public static IBaseCurve CreateFromSetValue(IBaseCurve_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBaseCurve
		{
			PocoInterface = value
		};
	}

	public IBaseCurve_SetValue ToSetValue()
	{
		return new IBaseCurve_SetValue
		{
			Type = Type,
			N = N,
			CurveAsset = CurveAsset
		};
	}
}
