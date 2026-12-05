using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TraceSpline : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TraceSpline? FbInstance;

	protected TraceSpline_SetValue? PocoInterface;

	public virtual string EffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectPath;
		}
		set
		{
			GetOrCreatePoco().EffectPath = value;
		}
	}

	public virtual int Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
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

	private TraceSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TraceSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TraceSpline_SetValue());
	}

	public static TraceSpline Create(Aki.TDConfigMgr.Action.Fb.TraceSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TraceSpline
		{
			FbInstance = instance
		};
	}

	public static TraceSpline CreateFromSetValue(TraceSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TraceSpline
		{
			PocoInterface = value
		};
	}

	public TraceSpline_SetValue ToSetValue()
	{
		return new TraceSpline_SetValue
		{
			EffectPath = EffectPath,
			Duration = Duration,
			SplineEntityId = SplineEntityId
		};
	}
}
