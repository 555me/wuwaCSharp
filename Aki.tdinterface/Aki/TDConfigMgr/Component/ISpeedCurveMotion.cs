using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpeedCurveMotion
{
	protected Aki.TDConfigMgr.Component.Fb.ISpeedCurveMotion? FbInstance;

	protected ISpeedCurveMotion_SetValue? PocoInterface;

	public virtual string? SpeedCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpeedCurve;
			}
			return PocoInterface?.SpeedCurve;
		}
		set
		{
			GetOrCreatePoco().SpeedCurve = value;
		}
	}

	private ISpeedCurveMotion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISpeedCurveMotion_SetValue());
	}

	public static ISpeedCurveMotion Create(Aki.TDConfigMgr.Component.Fb.ISpeedCurveMotion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpeedCurveMotion
		{
			FbInstance = instance
		};
	}

	public static ISpeedCurveMotion CreateFromSetValue(ISpeedCurveMotion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpeedCurveMotion
		{
			PocoInterface = value
		};
	}

	public ISpeedCurveMotion_SetValue ToSetValue()
	{
		return new ISpeedCurveMotion_SetValue
		{
			SpeedCurve = SpeedCurve
		};
	}
}
