using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQteHourglassConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IQteHourglassConfig? FbInstance;

	protected IQteHourglassConfig_SetValue? PocoInterface;

	public virtual int QteId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QteId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.QteId;
		}
		set
		{
			GetOrCreatePoco().QteId = value;
		}
	}

	public virtual float TrailTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrailTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TrailTime;
		}
		set
		{
			GetOrCreatePoco().TrailTime = value;
		}
	}

	public virtual string TrailCurveX
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrailCurveX;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TrailCurveX;
		}
		set
		{
			GetOrCreatePoco().TrailCurveX = value;
		}
	}

	public virtual string TrailCurveY
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrailCurveY;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TrailCurveY;
		}
		set
		{
			GetOrCreatePoco().TrailCurveY = value;
		}
	}

	private IQteHourglassConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQteHourglassConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQteHourglassConfig_SetValue());
	}

	public static IQteHourglassConfig Create(Aki.TDConfigMgr.Action.Fb.IQteHourglassConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQteHourglassConfig
		{
			FbInstance = instance
		};
	}

	public static IQteHourglassConfig CreateFromSetValue(IQteHourglassConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQteHourglassConfig
		{
			PocoInterface = value
		};
	}

	public IQteHourglassConfig_SetValue ToSetValue()
	{
		return new IQteHourglassConfig_SetValue
		{
			QteId = QteId,
			TrailTime = TrailTime,
			TrailCurveX = TrailCurveX,
			TrailCurveY = TrailCurveY
		};
	}
}
