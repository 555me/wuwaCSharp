using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGazeNextPointAfterInteract
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGazeNextPointAfterInteract Instance;

	private IGazeCondition? _GazeConditionCache;

	private bool _GazeConditionInited;

	private IGazePerformance? _GazePerformanceCache;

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
			_GazeConditionCache = IGazeCondition.Create(Instance.GazeCondition);
			return _GazeConditionCache;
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
			_GazePerformanceCache = IGazePerformance.Create(Instance.GazePerformance);
			return _GazePerformanceCache;
		}
	}

	public static IGazeNextPointAfterInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IGazeNextPointAfterInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGazeNextPointAfterInteract
		{
			Instance = instance.Value
		};
	}
}
