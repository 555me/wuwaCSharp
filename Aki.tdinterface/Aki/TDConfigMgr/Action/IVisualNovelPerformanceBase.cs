using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceBase? FbInstance;

	protected IVisualNovelPerformanceBase_SetValue? PocoInterface;

	public virtual EVisualNovelPerformanceType Type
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

	public virtual float? StartTime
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

	private IVisualNovelPerformanceBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceBase_SetValue());
	}

	public static IVisualNovelPerformanceBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceBase CreateFromSetValue(IVisualNovelPerformanceBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelPerformanceBase_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceBase_SetValue
		{
			Type = Type,
			StartTime = StartTime
		};
	}
}
