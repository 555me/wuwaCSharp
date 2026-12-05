using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseTraceSpline : ToggleScanSplineEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseTraceSpline? FbInstance;

	protected new ICloseTraceSpline_SetValue? PocoInterface;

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

	private ICloseTraceSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseTraceSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseTraceSpline_SetValue());
	}

	public static ICloseTraceSpline Create(Aki.TDConfigMgr.Action.Fb.ICloseTraceSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseTraceSpline
		{
			FbInstance = instance
		};
	}

	public static ICloseTraceSpline CreateFromSetValue(ICloseTraceSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseTraceSpline
		{
			PocoInterface = value
		};
	}

	public new ICloseTraceSpline_SetValue ToSetValue()
	{
		return new ICloseTraceSpline_SetValue
		{
			Type = Type,
			SplineEntityId = SplineEntityId
		};
	}
}
