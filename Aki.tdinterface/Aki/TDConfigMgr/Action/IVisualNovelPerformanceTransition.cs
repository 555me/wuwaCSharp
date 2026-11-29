using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceTransition : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceTransition? FbInstance;

	protected new IVisualNovelPerformanceTransition_SetValue? PocoInterface;

	private IVisualNovelTransitionPerformanceSolarSchool _TransitionPerformanceConfigCache;

	private bool _TransitionPerformanceConfigInited;

	public override EVisualNovelPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? StartTime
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

	public virtual IVisualNovelTransitionPerformanceSolarSchool TransitionPerformanceConfig
	{
		get
		{
			if (_TransitionPerformanceConfigInited)
			{
				return _TransitionPerformanceConfigCache;
			}
			_TransitionPerformanceConfigInited = true;
			if (FbInstance != null)
			{
				_TransitionPerformanceConfigCache = IVisualNovelTransitionPerformanceSolarSchool.Create(FbInstance.TransitionPerformanceConfig);
			}
			else
			{
				_TransitionPerformanceConfigCache = PocoInterface?.TransitionPerformanceConfig;
			}
			return _TransitionPerformanceConfigCache;
		}
		set
		{
			GetOrCreatePoco().TransitionPerformanceConfig = value;
			_TransitionPerformanceConfigInited = false;
		}
	}

	private IVisualNovelPerformanceTransition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceTransition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceTransition_SetValue());
	}

	public static IVisualNovelPerformanceTransition Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceTransition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceTransition
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceTransition CreateFromSetValue(IVisualNovelPerformanceTransition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceTransition
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformanceTransition_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceTransition_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			TransitionPerformanceConfig = TransitionPerformanceConfig
		};
	}
}
