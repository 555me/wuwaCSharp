using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelTransitionPerformanceConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionPerformanceConfigBase? FbInstance;

	protected IVisualNovelTransitionPerformanceConfigBase_SetValue? PocoInterface;

	public virtual EVisualNovelSubType Type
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

	private IVisualNovelTransitionPerformanceConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelTransitionPerformanceConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelTransitionPerformanceConfigBase_SetValue());
	}

	public static IVisualNovelTransitionPerformanceConfigBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionPerformanceConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelTransitionPerformanceConfigBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelTransitionPerformanceConfigBase CreateFromSetValue(IVisualNovelTransitionPerformanceConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelTransitionPerformanceConfigBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelTransitionPerformanceConfigBase_SetValue ToSetValue()
	{
		return new IVisualNovelTransitionPerformanceConfigBase_SetValue
		{
			Type = Type
		};
	}
}
