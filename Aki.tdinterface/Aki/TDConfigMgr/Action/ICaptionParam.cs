using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICaptionParam
{
	protected Aki.TDConfigMgr.Action.Fb.ICaptionParam? FbInstance;

	protected ICaptionParam_SetValue? PocoInterface;

	public virtual float? StartTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartTime;
			}
			return PocoInterface?.StartTime;
		}
		set
		{
			GetOrCreatePoco().StartTime = value;
		}
	}

	public virtual float? TotalTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TotalTime;
			}
			return PocoInterface?.TotalTime;
		}
		set
		{
			GetOrCreatePoco().TotalTime = value;
		}
	}

	public virtual float? IntervalTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IntervalTime;
			}
			return PocoInterface?.IntervalTime;
		}
		set
		{
			GetOrCreatePoco().IntervalTime = value;
		}
	}

	private ICaptionParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICaptionParam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICaptionParam_SetValue());
	}

	public static ICaptionParam Create(Aki.TDConfigMgr.Action.Fb.ICaptionParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICaptionParam
		{
			FbInstance = instance
		};
	}

	public static ICaptionParam CreateFromSetValue(ICaptionParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICaptionParam
		{
			PocoInterface = value
		};
	}

	public ICaptionParam_SetValue ToSetValue()
	{
		return new ICaptionParam_SetValue
		{
			StartTime = StartTime,
			TotalTime = TotalTime,
			IntervalTime = IntervalTime
		};
	}
}
