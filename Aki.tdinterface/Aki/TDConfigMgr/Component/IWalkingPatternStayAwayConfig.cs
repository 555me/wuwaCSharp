using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWalkingPatternStayAwayConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IWalkingPatternStayAwayConfig? FbInstance;

	protected IWalkingPatternStayAwayConfig_SetValue? PocoInterface;

	public virtual int SplineDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineDistance;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineDistance;
		}
		set
		{
			GetOrCreatePoco().SplineDistance = value;
		}
	}

	public virtual int? StayAwayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StayAwayTime;
			}
			return PocoInterface?.StayAwayTime;
		}
		set
		{
			GetOrCreatePoco().StayAwayTime = value;
		}
	}

	private IWalkingPatternStayAwayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWalkingPatternStayAwayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWalkingPatternStayAwayConfig_SetValue());
	}

	public static IWalkingPatternStayAwayConfig Create(Aki.TDConfigMgr.Component.Fb.IWalkingPatternStayAwayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWalkingPatternStayAwayConfig
		{
			FbInstance = instance
		};
	}

	public static IWalkingPatternStayAwayConfig CreateFromSetValue(IWalkingPatternStayAwayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWalkingPatternStayAwayConfig
		{
			PocoInterface = value
		};
	}

	public IWalkingPatternStayAwayConfig_SetValue ToSetValue()
	{
		return new IWalkingPatternStayAwayConfig_SetValue
		{
			SplineDistance = SplineDistance,
			StayAwayTime = StayAwayTime
		};
	}
}
