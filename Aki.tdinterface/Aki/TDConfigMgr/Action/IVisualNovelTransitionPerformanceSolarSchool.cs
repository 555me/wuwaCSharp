using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelTransitionPerformanceSolarSchool : IVisualNovelTransitionPerformanceConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionPerformanceSolarSchool? FbInstance;

	protected new IVisualNovelTransitionPerformanceSolarSchool_SetValue? PocoInterface;

	public override EVisualNovelSubType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IVisualNovelTransitionConfigBase TransitionConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionConfig;
			}
			return PocoInterface?.TransitionConfig;
		}
		set
		{
			GetOrCreatePoco().TransitionConfig = value;
		}
	}

	private IVisualNovelTransitionPerformanceSolarSchool_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelTransitionPerformanceSolarSchool 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelTransitionPerformanceSolarSchool_SetValue());
	}

	public static IVisualNovelTransitionPerformanceSolarSchool Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionPerformanceSolarSchool? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelTransitionPerformanceSolarSchool
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelTransitionPerformanceSolarSchool CreateFromSetValue(IVisualNovelTransitionPerformanceSolarSchool_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelTransitionPerformanceSolarSchool
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelTransitionPerformanceSolarSchool_SetValue ToSetValue()
	{
		return new IVisualNovelTransitionPerformanceSolarSchool_SetValue
		{
			Type = Type,
			TransitionConfig = TransitionConfig
		};
	}
}
