using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAxisLockScreenConfig : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.IAxisLockScreenConfig? FbInstance;

	protected IAxisLockScreenConfig_SetValue? PocoInterface;

	public virtual float TriggerAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerAngle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TriggerAngle;
		}
		set
		{
			GetOrCreatePoco().TriggerAngle = value;
		}
	}

	public virtual float FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeInTime;
		}
		set
		{
			GetOrCreatePoco().FadeInTime = value;
		}
	}

	public virtual float FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	private IAxisLockScreenConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAxisLockScreenConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAxisLockScreenConfig_SetValue());
	}

	public static IAxisLockScreenConfig Create(Aki.TDConfigMgr.Action.Fb.IAxisLockScreenConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAxisLockScreenConfig
		{
			FbInstance = instance
		};
	}

	public static IAxisLockScreenConfig CreateFromSetValue(IAxisLockScreenConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAxisLockScreenConfig
		{
			PocoInterface = value
		};
	}

	public IAxisLockScreenConfig_SetValue ToSetValue()
	{
		return new IAxisLockScreenConfig_SetValue
		{
			TriggerAngle = TriggerAngle,
			FadeInTime = FadeInTime,
			FadeOutTime = FadeOutTime
		};
	}
}
