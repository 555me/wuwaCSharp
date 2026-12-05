using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenTraceSpline : ToggleScanSplineEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenTraceSpline? FbInstance;

	protected new IOpenTraceSpline_SetValue? PocoInterface;

	public override ETraceSplineOptionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETraceSplineOptionType.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IOpenTraceSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenTraceSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenTraceSpline_SetValue());
	}

	public static IOpenTraceSpline Create(Aki.TDConfigMgr.Action.Fb.IOpenTraceSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenTraceSpline
		{
			FbInstance = instance
		};
	}

	public static IOpenTraceSpline CreateFromSetValue(IOpenTraceSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenTraceSpline
		{
			PocoInterface = value
		};
	}

	public new IOpenTraceSpline_SetValue ToSetValue()
	{
		return new IOpenTraceSpline_SetValue
		{
			Type = Type,
			SplineEntityId = SplineEntityId,
			Duration = Duration
		};
	}
}
