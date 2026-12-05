using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGazeNextPointAfterInteract
{
	protected Aki.TDConfigMgr.Component.Fb.IGazeNextPointAfterInteract? FbInstance;

	protected IGazeNextPointAfterInteract_SetValue? PocoInterface;

	private IGazeCondition _GazeConditionCache;

	private bool _GazeConditionInited;

	private IGazePerformance _GazePerformanceCache;

	private bool _GazePerformanceInited;

	public virtual IGazeCondition? GazeCondition
	{
		get
		{
			if (_GazeConditionInited)
			{
				return _GazeConditionCache;
			}
			_GazeConditionInited = true;
			if (FbInstance != null)
			{
				_GazeConditionCache = IGazeCondition.Create(FbInstance.GazeCondition);
			}
			else
			{
				_GazeConditionCache = PocoInterface?.GazeCondition;
			}
			return _GazeConditionCache;
		}
		set
		{
			GetOrCreatePoco().GazeCondition = value;
			_GazeConditionInited = false;
		}
	}

	public virtual IGazePerformance GazePerformance
	{
		get
		{
			if (_GazePerformanceInited)
			{
				return _GazePerformanceCache;
			}
			_GazePerformanceInited = true;
			if (FbInstance != null)
			{
				_GazePerformanceCache = IGazePerformance.Create(FbInstance.GazePerformance);
			}
			else
			{
				_GazePerformanceCache = PocoInterface?.GazePerformance;
			}
			return _GazePerformanceCache;
		}
		set
		{
			GetOrCreatePoco().GazePerformance = value;
			_GazePerformanceInited = false;
		}
	}

	private IGazeNextPointAfterInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGazeNextPointAfterInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGazeNextPointAfterInteract_SetValue());
	}

	public static IGazeNextPointAfterInteract Create(Aki.TDConfigMgr.Component.Fb.IGazeNextPointAfterInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGazeNextPointAfterInteract
		{
			FbInstance = instance
		};
	}

	public static IGazeNextPointAfterInteract CreateFromSetValue(IGazeNextPointAfterInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGazeNextPointAfterInteract
		{
			PocoInterface = value
		};
	}

	public IGazeNextPointAfterInteract_SetValue ToSetValue()
	{
		return new IGazeNextPointAfterInteract_SetValue
		{
			GazeCondition = GazeCondition,
			GazePerformance = GazePerformance
		};
	}
}
