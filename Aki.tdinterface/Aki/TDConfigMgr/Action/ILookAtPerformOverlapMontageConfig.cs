using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILookAtPerformOverlapMontageConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ILookAtPerformOverlapMontageConfig? FbInstance;

	protected ILookAtPerformOverlapMontageConfig_SetValue? PocoInterface;

	public virtual float? OverlapMontageLoopDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OverlapMontageLoopDuration;
			}
			return PocoInterface?.OverlapMontageLoopDuration;
		}
		set
		{
			GetOrCreatePoco().OverlapMontageLoopDuration = value;
		}
	}

	public virtual int? OverlapMontageRepeatTimes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OverlapMontageRepeatTimes;
			}
			return PocoInterface?.OverlapMontageRepeatTimes;
		}
		set
		{
			GetOrCreatePoco().OverlapMontageRepeatTimes = value;
		}
	}

	private ILookAtPerformOverlapMontageConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILookAtPerformOverlapMontageConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILookAtPerformOverlapMontageConfig_SetValue());
	}

	public static ILookAtPerformOverlapMontageConfig Create(Aki.TDConfigMgr.Action.Fb.ILookAtPerformOverlapMontageConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILookAtPerformOverlapMontageConfig
		{
			FbInstance = instance
		};
	}

	public static ILookAtPerformOverlapMontageConfig CreateFromSetValue(ILookAtPerformOverlapMontageConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILookAtPerformOverlapMontageConfig
		{
			PocoInterface = value
		};
	}

	public ILookAtPerformOverlapMontageConfig_SetValue ToSetValue()
	{
		return new ILookAtPerformOverlapMontageConfig_SetValue
		{
			OverlapMontageLoopDuration = OverlapMontageLoopDuration,
			OverlapMontageRepeatTimes = OverlapMontageRepeatTimes
		};
	}
}
