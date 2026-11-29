using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimePathConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ITimePathConfig? FbInstance;

	protected ITimePathConfig_SetValue? PocoInterface;

	public virtual float TotalTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TotalTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TotalTime;
		}
		set
		{
			GetOrCreatePoco().TotalTime = value;
		}
	}

	public virtual string TimePathCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimePathCurve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TimePathCurve;
		}
		set
		{
			GetOrCreatePoco().TimePathCurve = value;
		}
	}

	private ITimePathConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimePathConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimePathConfig_SetValue());
	}

	public static ITimePathConfig Create(Aki.TDConfigMgr.Component.Fb.ITimePathConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimePathConfig
		{
			FbInstance = instance
		};
	}

	public static ITimePathConfig CreateFromSetValue(ITimePathConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimePathConfig
		{
			PocoInterface = value
		};
	}

	public ITimePathConfig_SetValue ToSetValue()
	{
		return new ITimePathConfig_SetValue
		{
			TotalTime = TotalTime,
			TimePathCurve = TimePathCurve
		};
	}
}
