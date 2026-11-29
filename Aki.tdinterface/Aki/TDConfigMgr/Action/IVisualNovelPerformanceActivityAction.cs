using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceActivityAction : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceActivityAction? FbInstance;

	protected new IVisualNovelPerformanceActivityAction_SetValue? PocoInterface;

	private IVisualNovelActivityActionSolarSchool _ActivityActionConfigCache;

	private bool _ActivityActionConfigInited;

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

	public virtual IVisualNovelActivityActionSolarSchool ActivityActionConfig
	{
		get
		{
			if (_ActivityActionConfigInited)
			{
				return _ActivityActionConfigCache;
			}
			_ActivityActionConfigInited = true;
			if (FbInstance != null)
			{
				_ActivityActionConfigCache = IVisualNovelActivityActionSolarSchool.Create(FbInstance.ActivityActionConfig);
			}
			else
			{
				_ActivityActionConfigCache = PocoInterface?.ActivityActionConfig;
			}
			return _ActivityActionConfigCache;
		}
		set
		{
			GetOrCreatePoco().ActivityActionConfig = value;
			_ActivityActionConfigInited = false;
		}
	}

	private IVisualNovelPerformanceActivityAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceActivityAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceActivityAction_SetValue());
	}

	public static IVisualNovelPerformanceActivityAction Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceActivityAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceActivityAction
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceActivityAction CreateFromSetValue(IVisualNovelPerformanceActivityAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceActivityAction
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformanceActivityAction_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceActivityAction_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			ActivityActionConfig = ActivityActionConfig
		};
	}
}
